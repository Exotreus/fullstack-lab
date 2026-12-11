using NotesDb.Data;
using NotesDb.Models;

namespace NotesDb;

class Program {
    static async Task Main(string[] args) {
        using var db = new NotesDBContext();
        db.Database.EnsureCreated();

        db.Notes.Add(new Note {
            Id = 0,
            Title = "Siemka",
            Content = "Nowiutka notatka"
        });

        db.SaveChanges();

        var notes = db.Notes.ToList();

        foreach (var note in notes) {
            Console.WriteLine($"{note.Id}: {note.Title}\n{note.Content}\n");
        }
    }
}
