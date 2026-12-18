using NotesApp.Data;
using NotesApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace NotesApp.Controllers
{
    [ApiController]
    [Route("api/notes")]
    public class NotesApiController : ControllerBase
    {
        //Class variables
        private readonly NoteDbContext _db;

        //Constructor
        public NotesApiController(NoteDbContext db) => _db = db;

        //APIs
        // GET: api/notes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Note>>> GetAll()
        {
            var notes = await _db.Notes
                .OrderByDescending(n => n.CreatedUtc)
                .ToListAsync();
            return Ok(notes);
        }

        //GET: api/notes/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Note>> GetById(int id)
        {
            var note = await _db.Notes.FindAsync(id);
            if (note == null) return NotFound();
            return Ok(note);
        }


        //POST: api/notes
        [HttpPost, Microsoft.AspNetCore.Authorization.Authorize]
        public async Task<ActionResult<Note>> Create(Note note)
        {
            //Validate the model
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            //Create and save the note
            note.Id = 0;
            note.ImagePath = null;
            note.CreatedUtc = DateTime.UtcNow;
            _db.Notes.Add(note);
            await _db.SaveChangesAsync();
            
            //Return 201 Created
            return CreatedAtAction(nameof(GetById), new {id = note.Id }, note);
        }
    }
}
