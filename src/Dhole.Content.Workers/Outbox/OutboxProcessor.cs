using System.Text.Json;
using CustomCodeFramework.Messaging.Outbox;
using CustomCodeFramework.Messaging.Outbox.Processing;
using CustomCodeFramework.Redis.Streams.Abstractions;
using CustomCodeFramework.Redis.Streams.Messages;
using Dhole.Content.Persistence.DbContexts;
using Dhole.Content.Persistence.Messaging;
using Microsoft.EntityFrameworkCore;

namespace Dhole.Content.Worker.Outbox;

internal sealed class OutboxProcessor(ServiceDbContext db, IRedisStreamPublisher publisher, IConfiguration configuration, ILogger<OutboxProcessor> logger) : IOutboxProcessor
{
    public async Task<OutboxProcessingResult> ProcessAsync(int batchSize, CancellationToken ct = default)
    {
        var messages = await db.OutboxMessages.Where(x => x.Status == OutboxMessageStatus.Pending).OrderBy(x => x.CreatedAtUtc).Take(batchSize).ToListAsync(ct);
        if (messages.Count == 0) return OutboxProcessingResult.Empty;
        var processed = 0;
        var failed = 0;
        foreach (var message in messages)
        {
            try
            {
                var payload = JsonSerializer.Deserialize<object>(message.PayloadJson);
                foreach (var streamName in ResolveStreamNames(message.EventName))
                {
                    await publisher.PublishAsync(new RedisStreamMessage
                    {
                        StreamName = streamName,
                        MessageType = message.EventName,
                        Payload = payload ?? message.PayloadJson,
                        Headers = CreateHeaders(message)
                    }, ct);
                }
                message.Status = OutboxMessageStatus.Processed;
                message.ProcessedAtUtc = DateTime.UtcNow;
                message.ErrorMessage = null;
                processed++;
            }
            catch (Exception ex)
            {
                message.RetryCount++;
                message.Status = message.EventName == AnalyticsChange.EventName && message.RetryCount < 5
                    ? OutboxMessageStatus.Pending : OutboxMessageStatus.Failed;
                message.ErrorMessage = ex.Message;
                failed++;
                logger.LogError(ex, "Failed to publish Content outbox event {EventId} ({EventName}).", message.EventId, message.EventName);
            }
        }
        await db.SaveChangesAsync(ct);
        var more = await db.OutboxMessages.AnyAsync(x => x.Status == OutboxMessageStatus.Pending, ct);
        return new OutboxProcessingResult(processed, failed, more);
    }

    private IReadOnlyCollection<string> ResolveStreamNames(string eventName)
    {
        if (eventName == AnalyticsChange.EventName)
            return [AnalyticsChange.ResolveStream(configuration)];
        if (eventName is "content.item.changed.v1" or "content.menu.changed.v1"
            or "content.setting.changed.v1")
            return ["dhole.content.realtime.v1"];
        var configured = configuration[$"Redis:Streams:Destinations:{eventName}"] ?? configuration["Redis:Streams:DefaultStreamName"] ?? "dhole.content.events";
        var streams = configured.Split([';', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Distinct(StringComparer.Ordinal).ToArray();
        return streams.Length == 0 ? ["dhole.content.events"] : streams;
    }

    private static Dictionary<string, string> CreateHeaders(OutboxMessage message)
    {
        var headers = new Dictionary<string, string>
        {
            ["event_id"] = message.EventId.ToString(),
            ["event_type"] = message.EventType,
            ["event_name"] = message.EventName,
            ["source_service"] = message.SourceService,
            ["created_at_utc"] = message.CreatedAtUtc.ToString("O")
        };
        if (!string.IsNullOrWhiteSpace(message.CorrelationId)) headers["correlation_id"] = message.CorrelationId;
        return headers;
    }
}
