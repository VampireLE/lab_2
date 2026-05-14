using Lab.Part2.Library.Data;

namespace Lab.Part2.Library.Repositories;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly LibraryDbContext _context;
    private IBookRepository? _books;
    private IAuthorRepository? _authors;

    public UnitOfWork(LibraryDbContext context) => _context = context;

    public IBookRepository Books => _books ??= new BookRepository(_context);

    public IAuthorRepository Authors => _authors ??= new AuthorRepository(_context);

    public int SaveChanges() => _context.SaveChanges();

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _context.SaveChangesAsync(cancellationToken);
}
