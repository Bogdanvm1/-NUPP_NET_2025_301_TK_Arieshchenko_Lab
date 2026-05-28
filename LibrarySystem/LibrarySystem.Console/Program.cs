using LibrarySystem.Common.Models;
using LibrarySystem.Common.Services;
using LibrarySystem.Common.Extensions;

var service = new CrudService<Book>();

// событие
service.OnOperation += message =>
{
    Console.WriteLine($"EVENT: {message}");
};

// создание объектов
var book1 = new Book
{
    Id = Guid.NewGuid(),
    Title = "c# basics",
    Year = 2025,
    Author = "John Smith",
    Pages = 300,
    Genre = "Programming"
};

var book2 = new Book
{
    Id = Guid.NewGuid(),
    Title = "oop in c#",
    Year = 2024,
    Author = "Mike Brown",
    Pages = 250,
    Genre = "Education"
};

// Create
service.Create(book1);
service.Create(book2);

// ReadAll
Console.WriteLine("\nALL BOOKS:");

foreach (var book in service.ReadAll())
{
    Console.WriteLine(
        $"{book.Title.ToUpperFirst()} | {book.Author} | {book.Year}");
}

// static method
CrudService<Book>.PrintServiceInfo();

// Remove
service.Remove(book1);

Console.WriteLine("\nAFTER REMOVE:");

foreach (var book in service.ReadAll())
{
    Console.WriteLine(book.Title);
}