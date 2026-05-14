using Lab.Part2.Library.Domain;

namespace Lab.Part2.Library.Repositories;

public interface IAuthorRepository : IRepository<Author>, IRepositoryAsync<Author>
{
    IReadOnlyList<Author> FindByNameSubstring(string part);

    Task<IReadOnlyList<Author>> FindByNameSubstringAsync(string part, CancellationToken cancellationToken = default);
}
