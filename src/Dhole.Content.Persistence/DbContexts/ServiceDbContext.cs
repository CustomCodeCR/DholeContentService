using Microsoft.Extensions.Configuration;
using System.Text.Json;using CustomCodeFramework.Core.Domain.Entities;using CustomCodeFramework.Messaging.Inbox;using CustomCodeFramework.Messaging.Outbox;using CustomCodeFramework.Postgres.EntityFramework.Configurations;using CustomCodeFramework.Postgres.EntityFramework.DbContexts;using Dhole.Content.Domain.ContentItems.Entities;using Dhole.Content.Domain.Media.Entities;using Dhole.Content.Domain.Navigation.Entities;using Dhole.Content.Domain.Settings.Entities;using Dhole.Content.Domain.Taxonomies.Entities;using Dhole.Content.Persistence.Auditing;using Dhole.Content.Persistence.Messaging;using Microsoft.EntityFrameworkCore;
namespace Dhole.Content.Persistence.DbContexts;
public sealed class ServiceDbContext(DbContextOptions<ServiceDbContext> options, IConfiguration? realtimeConfiguration = null):AppDbContextBase(options)
{
    private const string SourceService="DholeContentService";
    public DbSet<Dhole.Content.Domain.Signatures.EmailSignature> EmailSignatures=>Set<Dhole.Content.Domain.Signatures.EmailSignature>();
    public DbSet<ContentItem> ContentItems=>Set<ContentItem>();public DbSet<ContentRevision> ContentRevisions=>Set<ContentRevision>();public DbSet<ContentTaxonomy> ContentTaxonomies=>Set<ContentTaxonomy>();public DbSet<TaxonomyTerm> TaxonomyTerms=>Set<TaxonomyTerm>();public DbSet<MediaReference> MediaReferences=>Set<MediaReference>();public DbSet<NavigationMenu> NavigationMenus=>Set<NavigationMenu>();public DbSet<NavigationMenuItem> NavigationMenuItems=>Set<NavigationMenuItem>();public DbSet<SiteSetting> SiteSettings=>Set<SiteSetting>();public DbSet<OutboxMessage> OutboxMessages=>Set<OutboxMessage>();public DbSet<InboxMessage> InboxMessages=>Set<InboxMessage>();
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken=default){AppendRealtimeInvalidations();AddDomainEventsToOutbox();return base.SaveChangesAsync(cancellationToken);}public override int SaveChanges(){AppendRealtimeInvalidations();AddDomainEventsToOutbox();return base.SaveChanges();}
    protected override void OnModelCreating(ModelBuilder modelBuilder){modelBuilder.HasDefaultSchema("content");base.OnModelCreating(modelBuilder);modelBuilder.ApplyConfigurationsFromAssembly(typeof(ServiceDbContext).Assembly);modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());modelBuilder.ApplyConfiguration(new InboxMessageConfiguration());}
    private void AppendRealtimeInvalidations()
    {
        if (!ContentRealtimeInvalidation.IsEnabled(realtimeConfiguration))
            return;
        ChangeTracker.DetectChanges();
        foreach (var entry in ChangeTracker.Entries()
            .Where(x => x.State is EntityState.Added or EntityState.Modified or EntityState.Deleted).ToArray())
        {
            var resource = entry.Entity switch
            {
                Dhole.Content.Domain.Signatures.EmailSignature => ("signature-list", ContentRealtimeInvalidation.SignatureListId),
                _ => ("", Guid.Empty)
            };
            if (resource.Item2 == Guid.Empty) continue;
            var eventId = Guid.NewGuid();
            var now = DateTimeOffset.UtcNow;
            var correlation = eventId.ToString("D");
            var eventType = ContentRealtimeInvalidation.EventType(resource.Item1);
            OutboxMessages.Add(new OutboxMessage
            {
                EventId = eventId,
                EventType = eventType,
                EventName = eventType,
                SourceService = SourceService,
                PayloadJson = ContentRealtimeInvalidation.Serialize(
                    eventId, resource.Item2, resource.Item1,
                    ContentRealtimeInvalidation.NextVersionHint(), now, correlation),
                CorrelationId = correlation,
                Status = OutboxMessageStatus.Pending,
                RetryCount = 0,
                CreatedAtUtc = now.UtcDateTime
            });
        }
    }

    private void AddDomainEventsToOutbox(){var roots=ChangeTracker.Entries().Select(x=>x.Entity).OfType<AggregateRoot<Guid>>().Where(x=>x.DomainEvents.Count>0).ToList();if(roots.Count==0)return;var messages=new List<OutboxMessage>();foreach(var root in roots){foreach(var e in root.DomainEvents){var correlation=AuditExecutionContextAccessor.Current?.CorrelationId??Guid.NewGuid();messages.Add(new OutboxMessage{EventId=e.EventId,EventType=DomainEventOutboxMapper.GetEventType(e),EventName=DomainEventOutboxMapper.GetEventName(e),SourceService=SourceService,PayloadJson=JsonSerializer.Serialize(e,e.GetType()),HeadersJson=null,CorrelationId=correlation.ToString(),Status=OutboxMessageStatus.Pending,RetryCount=0,ErrorMessage=null,CreatedAtUtc=DateTime.UtcNow});}root.ClearDomainEvents();}OutboxMessages.AddRange(messages);}
}
