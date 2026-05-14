using Lab.Part2.Library.Data;
using Lab.Part2.Library.Domain;
using Microsoft.EntityFrameworkCore;

namespace Lab.Part2.Library.Repositories;

public sealed class AuthorRepository : GenericRepository<Author>, IAuthorRepository
{
    public AuthorRepository(LibraryDbContext context)
        : base(context)
    {
    }

    public IReadOnlyList<Author> FindByNameSubstring(string part)
    {
        var p = part.Trim();
        return Context.Authors.AsNoTracking()
            .Where(a => EF.Functions.Like(a.Name, $"%{p}%"))
            .OrderBy(a => a.Name)
            .ToList();
    }

    public async Task<IReadOnlyList<Author>> FindByNameSubstringAsync(string part, CancellationToken cancellationToken = default)
    {
        var p = part.Trim();
        return await Context.Authors.AsNoTracking()
            .Where(a => EF.Functions.Like(a.Name, $"%{p}%"))
            .OrderBy(a => a.Name)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }
}
