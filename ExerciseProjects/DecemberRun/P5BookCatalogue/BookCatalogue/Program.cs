using BookCatalogue.Data;
using BookCatalogue.Models;
using Microsoft.EntityFrameworkCore;

namespace BookCatalogue;

class Program {
    static void Main(string[] args) {
        using var context = new CatalogueDBContext();

        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();

        Author author = new() {
            Id = 0,
            Name = "Jan Dupa",
            Books = [
                new Book { Title = "Siema" },
                new Book { Title = "To ja" },
                new Book { Title = "n dupa"}
            ]
        };

        context.Authors.Add(author);
        context.SaveChanges();

        var books = context.Books
            .Where(b => b.AuthorId == author.Id)
            .Include(b => b.Author)
            .ToList();

        foreach (var book in books) {
            Console.WriteLine($"{book.Id}: {book.Title} - {book.Author.Name}");
        }
    }
}
