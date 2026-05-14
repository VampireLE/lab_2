namespace Lab.Part2.Library.Domain;

public class Book : IHasIntId
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int PublishedYear { get; set; }

    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;
}
