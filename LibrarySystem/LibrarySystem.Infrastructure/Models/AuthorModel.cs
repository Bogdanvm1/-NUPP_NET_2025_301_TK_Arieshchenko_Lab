namespace LibrarySystem.Infrastructure.Models;

public class AuthorModel
{
    public int Id { get; set; }

    public string Name { get; set; }

    public int Age { get; set; }

    // One-to-Many
    public List<BookModel> Books { get; set; } = new();
}