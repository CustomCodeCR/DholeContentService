using CustomCodeFramework.Postgres.EntityFramework.Repositories;
using Dhole.Content.Application.Abstractions.Repositories;
using Dhole.Content.Domain.Signatures;
using Dhole.Content.Persistence.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Dhole.Content.Persistence.Repositories;

public sealed class EmailSignatureRepository(ServiceDbContext db) : EfRepository<EmailSignature, Guid>(db), IEmailSignatureRepository
{
    public async Task<(IReadOnlyCollection<EmailSignature> Items, int Total)> BrowseAsync(string? search, int offset, int limit, CancellationToken ct)
    {
        var query = db.Set<EmailSignature>().AsNoTracking().Where(x => !x.IsDeleted);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(x => (x.Name + " " + x.Surname).ToLower().Contains(term) ||
                x.Email.ToLower().Contains(term) || x.Job.ToLower().Contains(term));
        }
        var total = await query.CountAsync(ct);
        var items = await query.OrderBy(x => x.Name).ThenBy(x => x.Surname).ThenBy(x => x.Id).Skip(offset).Take(limit).ToListAsync(ct);
        return (items, total);
    }
}
