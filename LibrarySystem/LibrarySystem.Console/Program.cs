using LibrarySystem.Common.Models;
using LibrarySystem.Common.Services;

var service = new CrudServiceAsync<Book>();

// lock
object locker = new();

Console.WriteLine("Creating books...");

// многопоточность
Parallel.For(0, 1000, async i =>
{
    var book = Book.CreateNew();

    lock (locker)
    {
        Console.WriteLine($"Created: {book.Title}");
    }

    await service.CreateAsync(book);
});

var books = await service.ReadAllAsync();

Console.WriteLine($"\nTotal books: {books.Count()}");

// LINQ
Console.WriteLine($"Min pages: {books.Min(x => x.Pages)}");

Console.WriteLine($"Max pages: {books.Max(x => x.Pages)}");

Console.WriteLine($"Average pages: {books.Average(x => x.Pages)}");

// pagination
var page = await service.ReadAllAsync(1, 10);

Console.WriteLine("\nFIRST PAGE:");

foreach (var item in page)
{
    Console.WriteLine(item.Title);
}

// save file
await service.SaveAsync();

Console.WriteLine("\nSaved to file.");