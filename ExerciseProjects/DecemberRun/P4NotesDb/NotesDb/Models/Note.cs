using System;
using System.Collections.Generic;
using System.Text;

namespace NotesDb.Models;

public class Note {
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}