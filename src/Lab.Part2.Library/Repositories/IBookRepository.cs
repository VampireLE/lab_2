using Lab.Part2.Library.Domain;

namespace Lab.Part2.Library.Repositories;

public interface IBookRepository : IRepository<Book>, IRepositoryAsync<Book>
{
    IReadOnlyList<Book> GetByAuthorId(int authorId);
    IReadOnlyList<Book> GetByPriceRange(decimal minPrice, decimal maxPrice);

    Task<IReadOnlyList<Book>> GetByAuthorIdAsync(int authorId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Book>> GetByPriceRangeAsync(decimal minPrice, decimal maxPrice, CancellationToken cancellationToken = default);
}
