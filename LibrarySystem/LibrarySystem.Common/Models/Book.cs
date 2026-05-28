namespace LibrarySystem.Common.Models;

public class Book : Item
{
    public string Author { get; set; }
    public int Pages { get; set; }
    public string Genre { get; set; }

    // конструктор
    public Book()
    {
    }
}