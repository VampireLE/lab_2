using Lab.Part2.Library.Data;
using Lab.Part2.Library.Domain;
using Lab.Part2.Library.Repositories;
using Microsoft.EntityFrameworkCore;

Console.OutputEncoding = System.Text.Encoding.UTF8;
var dbPath = Path.Combine(AppContext.BaseDirectory, "library.db");
var options = new DbContextOptionsBuilder<LibraryDbContext>()
    .UseSqlite($"Data Source={dbPath}")
    .Options;

await using var context = new LibraryDbContext(options);
await context.Database.EnsureDeletedAsync();
await context.Database.EnsureCreatedAsync();

var uow = new UnitOfWork(context);

Console.WriteLine("=== Часть 2. Репозиторий + Unit of Work (SQLite) ===\n");

var pushkin = new Author { Name = "А.С. Пушкин" };
uow.Authors.Add(pushkin);
await uow.SaveChangesAsync();

var book1 = new Book
{
    Title = "Капитанская дочка",
    Price = 350m,
    PublishedYear = 1836,
    AuthorId = pushkin.Id,
};
uow.Books.Add(book1);
await uow.SaveChangesAsync();

Console.WriteLine($"Добавлен автор Id={pushkin.Id}, книга Id={book1.Id}");

var loaded = uow.Books.GetById(book1.Id);
Console.WriteLine($"Чтение по Id: {loaded.Title}, автор Id={loaded.AuthorId}");

var byAuthor = uow.Books.GetByAuthorId(pushkin.Id);
Console.WriteLine($"Книги автора {pushkin.Name}: {byAuthor.Count}");

var cheap = uow.Books.GetByPriceRange(100m, 400m);
Console.WriteLine($"Книги ценой 100–400: {string.Join(", ", cheap.Select(b => b.Title))}");

loaded.Price = 399m;
uow.Books.Update(loaded);
await uow.SaveChangesAsync();
Console.WriteLine("Цена обновлена.");

var authorsFound = await uow.Authors.FindByNameSubstringAsync("Пушк");
Console.WriteLine($"Поиск автора по подстроке: {string.Join(", ", authorsFound.Select(a => a.Name))}");

uow.Books.Delete(book1.Id);
await uow.SaveChangesAsync();
Console.WriteLine("Книга удалена.");

Console.WriteLine($"\nФайл БД: {dbPath}");
