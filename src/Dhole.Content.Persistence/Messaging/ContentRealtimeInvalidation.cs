using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace Dhole.Content.Persistence.Messaging;

/// <summary>
/// F6: scoped invalidation only. No CMS drafts, client/submission data,
/// agent credentials, request bodies, browser snapshots or private URLs.
/// REST owner authorization is required for any downstream subscription.
/// </summary>
public static class ContentRealtimeInvalidation
{
    public const string ReleaseId = "rt-20261107-01";
    public const string Stream = "dhole.content.realtime.v1";
    public static readonly Guid SignatureListId = Guid.Parse("00000000-0000-4000-8000-000000000066");
    private static long _lastMicrosecond;

    public static bool IsEnabled(IConfiguration? config) =>
        config?.GetValue<bool>("Features:UniversalRealtimeEnabled") == true &&
        config.GetValue<bool>("Realtime:Outbox:Enabled") &&
        config.GetValue<bool>("Realtime:BatchApproved") &&
        string.Equals(config["Realtime:ReleaseId"], ReleaseId, StringComparison.Ordinal);

    public static string EventType(string kind) => kind switch
    {
        "item" => "content.item.changed.v1",
        "menu" => "content.menu.changed.v1",
        "setting" => "content.setting.changed.v1",
        "signature-list" => "content.signature-list.changed.v1",
        _ => throw new ArgumentException("Unapproved Content realtime resource.", nameof(kind))
    };

    public static long NextVersionHint()
    {
        while (true)
        {
            var micros = (DateTimeOffset.UtcNow.Ticks - DateTimeOffset.UnixEpoch.Ticks) / 10;
            var before = Volatile.Read(ref _lastMicrosecond);
            var next = Math.Max(micros, before + 1);
            if (Interlocked.CompareExchange(ref _lastMicrosecond, next, before) == before)
                return next;
        }
    }

    public static string Serialize(Guid eventId, Guid resourceId, string kind,
        long version, DateTimeOffset utc, string correlationId)
    {
        if ((kind == "signature-list" && resourceId != SignatureListId) || eventId == Guid.Empty || resourceId == Guid.Empty || version <= 0 ||
            utc.Offset != TimeSpan.Zero || string.IsNullOrWhiteSpace(correlationId))
            throw new ArgumentException("Invalid realtime Content resource.");
        var eventType = EventType(kind);
        return JsonSerializer.Serialize(new
        {
            eventId,
            eventType,
            schemaVersion = 1,
            aggregateType = kind,
            aggregateId = resourceId.ToString("D"),
            aggregateVersion = version,
            occurredAtUtc = utc,
            producer = "DholeContentService",
            correlationId,
            audienceRef = $"content:{kind}:{resourceId:D}",
            payload = new { changedFields = new[] { "resource" } }
        });
    }
}
