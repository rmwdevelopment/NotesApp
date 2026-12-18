using NotesApp.Models;
using Microsoft.EntityFrameworkCore;

namespace NotesApp.Data
{
    public class NoteDbContext : DbContext
    {
        public NoteDbContext(DbContextOptions<NoteDbContext> options)
            : base(options) { }

        public DbSet<Note> Notes => Set<Note>();
    }
}
