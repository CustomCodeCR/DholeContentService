using Dhole.Content.Domain.Signatures;
using Dhole.Content.Persistence.DbContexts;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Dhole.Content.UnitTests;

public sealed class EmailSignatureTests
{
    [Fact]
    public void OnlyNameRequiredAndPreservesAccents()
    {
        var signature = EmailSignature.Create(Guid.NewGuid(), new(" José ", " Muñoz ", null, null, null, null, null), null);
        Assert.Equal("José", signature.Name);
        Assert.Equal("Muñoz", signature.Surname);
        Assert.Equal("", signature.Email);
        Assert.Equal(1, signature.Revision);
    }
    [Fact]
    public void RejectsInvalidEmailAndOrphanExtension()
    {
        Assert.Throws<ArgumentException>(() => new SignatureFields("Test", null, null, "not-mail", null, null, null).Normalize());
        Assert.Throws<ArgumentException>(() => new SignatureFields("Test", null, null, null, null, "107", null).Normalize());
        Assert.Throws<ArgumentException>(() => new SignatureFields(" ", null, null, null, null, null, null).Normalize());
    }
    [Fact]
    public void UpdateAndDeleteIncrementRevision()
    {
        var signature = EmailSignature.Create(Guid.NewGuid(), new("Test", null, null, null, null, null, null), null);
        signature.Update(new("Test", null, "Developer", "test@example.com", null, null, null), null);
        Assert.Equal(2, signature.Revision);
        signature.Delete(null);
        Assert.True(signature.IsDeleted);
        Assert.Equal(3, signature.Revision);
    }
    [Fact]
    public void SignatureListInvalidationIsMetadataOnlyAndUsesFixedAudience()
    {
        var id = Dhole.Content.Persistence.Messaging.ContentRealtimeInvalidation.SignatureListId;
        var json = Dhole.Content.Persistence.Messaging.ContentRealtimeInvalidation.Serialize(Guid.NewGuid(), id,
            "signature-list", 1, DateTimeOffset.UtcNow, "test");
        using var doc = System.Text.Json.JsonDocument.Parse(json);
        Assert.Equal($"content:signature-list:{id:D}", doc.RootElement.GetProperty("audienceRef").GetString());
        Assert.Equal("content.signature-list.changed.v1", doc.RootElement.GetProperty("eventType").GetString());
        Assert.Throws<ArgumentException>(() => Dhole.Content.Persistence.Messaging.ContentRealtimeInvalidation.Serialize(
            Guid.NewGuid(), Guid.NewGuid(), "signature-list", 1, DateTimeOffset.UtcNow, "test"));
    }
    [Fact]
    public void RevisionIsOptimisticConcurrencyToken()
    {
        var options = new DbContextOptionsBuilder<ServiceDbContext>().UseNpgsql("Host=localhost;Database=test;Username=test;Password=test").Options;
        using var db = new ServiceDbContext(options);
        var entity = db.Model.FindEntityType(typeof(EmailSignature));
        Assert.NotNull(entity);
        Assert.True(entity!.FindProperty(nameof(EmailSignature.Revision))!.IsConcurrencyToken);
    }
}
