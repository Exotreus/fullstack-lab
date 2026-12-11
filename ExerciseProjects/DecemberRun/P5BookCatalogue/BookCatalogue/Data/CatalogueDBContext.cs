using System;
using System.Collections.Generic;
using System.Text;
using BookCatalogue.Models;
using Microsoft.EntityFrameworkCore;

namespace BookCatalogue.Data;

public class CatalogueDBContext :  DbContext {
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Book> Books => Set<Book>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
        base.OnConfiguring(optionsBuilder);

        optionsBuilder.UseSqlite("Data Source=bookcatalogue.db");
    }
}
