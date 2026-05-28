using LibrarySystem.Infrastructure.Data;
using LibrarySystem.Infrastructure.Models;
using LibrarySystem.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var options =
    new DbContextOptionsBuilder<LibraryContext>()
        .UseSqlite("Data Source=library.db")
        .Options;

var context = new LibraryContext(options);

await context.Database.MigrateAsync();

var repository = new Repository<BookModel>(context);

// author
var author = new AuthorModel
{
    Name = "John Smith",
    Age = 45
};

context.Authors.Add(author);

await context.SaveChangesAsync();

// book
var book = new BookModel
{
    Title = "EF Core Guide",
    Year = 2025,
    Pages = 450,
    AuthorId = author.Id
};

// add
await repository.AddAsync(book);

Console.WriteLine("Book added to database");

// get all
var books = await repository.GetAllAsync();

Console.WriteLine("\nBOOKS:");

foreach (var item in books)
{
    Console.WriteLine(
        $"{item.Title} | {item.Year} | {item.Pages}");
}