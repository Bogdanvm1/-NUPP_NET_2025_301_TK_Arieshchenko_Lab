namespace LibrarySystem.Common.Models;

public class Item
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public int Year { get; set; }

    // статическое поле
    public static int ItemsCount;

    // конструктор
    public Item()
    {
        ItemsCount++;
    }

    // метод
    public void PrintInfo()
    {
        Console.WriteLine($"{Title} ({Year})");
    }
}