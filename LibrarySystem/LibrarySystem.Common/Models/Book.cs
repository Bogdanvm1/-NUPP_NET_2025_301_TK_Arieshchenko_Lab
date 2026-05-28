namespace LibrarySystem.Common.Models;

public class Book : Item
{
    public string Author { get; set; }

    public int Pages { get; set; }

    public string Genre { get; set; }

    // static factory method
    public static Book CreateNew()
    {
        var random = new Random();

        return new Book
        {
            Id = Guid.NewGuid(),
            Title = $"Book {random.Next(1, 1000)}",
            Year = random.Next(2000, 2025),
            Author = $"Author {random.Next(1, 100)}",
            Pages = random.Next(100, 1000),
            Genre = "Programming"
        };
    }
}