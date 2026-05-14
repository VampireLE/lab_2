using Lab.Part2.Library.Data;
using Lab.Part2.Library.Domain;
using Microsoft.EntityFrameworkCore;

namespace Lab.Part2.Library.Repositories;

public sealed class BookRepository : GenericRepository<Book>, IBookRepository
{
    public BookRepository(LibraryDbContext context)
        : base(context)
    {
    }

    public IReadOnlyList<Book> GetByAuthorId(int authorId) =>
        Context.Books.AsNoTracking().Where(b => b.AuthorId == authorId).ToList();

    public IReadOnlyList<Book> GetByPriceRange(decimal minPrice, decimal maxPrice) =>
        Context.Books.AsNoTracking()
            .Where(b => b.Price >= minPrice && b.Price <= maxPrice)
            .OrderBy(b => b.Price)
            .ToList();

    public async Task<IReadOnlyList<Book>> GetByAuthorIdAsync(int authorId, CancellationToken cancellationToken = default) =>
        await Context.Books.AsNoTracking()
            .Where(b => b.AuthorId == authorId)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

    public async Task<IReadOnlyList<Book>> GetByPriceRangeAsync(decimal minPrice, decimal maxPrice, CancellationToken cancellationToken = default) =>
        await Context.Books.AsNoTracking()
            .Where(b => b.Price >= minPrice && b.Price <= maxPrice)
            .OrderBy(b => b.Price)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
}
