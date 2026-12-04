using CustomCodeFramework.Persistence.Abstractions;
using Dhole.Content.Domain.Signatures;

namespace Dhole.Content.Application.Abstractions.Repositories;

public interface IEmailSignatureRepository : IRepository<EmailSignature, Guid>
{
    Task<(IReadOnlyCollection<EmailSignature> Items, int Total)> BrowseAsync(string? search, int offset, int limit, CancellationToken ct);
}
