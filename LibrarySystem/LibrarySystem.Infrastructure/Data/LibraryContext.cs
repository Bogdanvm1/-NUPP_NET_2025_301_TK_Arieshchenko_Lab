using LibrarySystem.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Data;

public class LibraryContext : DbContext
{
    public DbSet<BookModel> Books { get; set; }

    public DbSet<AuthorModel> Authors { get; set; }

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite(
            "Data Source=library.db");
    }

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        // One-to-Many
        modelBuilder.Entity<BookModel>()
            .HasOne(b => b.Author)
            .WithMany(a => a.Books)
            .HasForeignKey(b => b.AuthorId);
    }
}