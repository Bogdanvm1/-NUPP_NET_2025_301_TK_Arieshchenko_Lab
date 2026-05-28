namespace LibrarySystem.Infrastructure.Models;

public class BookModel
{
    public int Id { get; set; }

    public string Title { get; set; }

    public int Year { get; set; }

    public int Pages { get; set; }

    public int AuthorId { get; set; }

    public AuthorModel Author { get; set; }
}