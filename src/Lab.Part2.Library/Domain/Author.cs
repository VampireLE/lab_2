namespace Lab.Part2.Library.Domain;

public class Author : IHasIntId
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<Book> Books { get; set; } = new List<Book>();
}
