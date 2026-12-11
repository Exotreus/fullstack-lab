using System;
using System.Collections.Generic;
using System.Text;

namespace BookCatalogue.Models;

public class Author {
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<Book> Books { get; set; } = [];
}