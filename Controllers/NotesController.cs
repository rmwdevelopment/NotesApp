using NotesApp.Data;
using NotesApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using NotesApp.Options;

namespace NotesApp.Controllers
{
    [AutoValidateAntiforgeryToken]
    public class NotesController : Controller
    {
        private readonly NoteDbContext _db;

        //Constructor
        private readonly IWebHostEnvironment _env;
        private readonly SiteOptions _site;
        public NotesController(NoteDbContext db, IWebHostEnvironment env, IOptions<SiteOptions> site)
            => (_db, _env, _site) = (db, env, site.Value);

        // From ImageLibrary's Upload page
        private const long MaxFileSizeBytes = 2 * 1024 * 1024; //2 MB

        // Validate the Image (from ImageLibrary's Upload page)
        private void CheckImage(IFormFile? Image)
        {
            if (Image == null)
            {
                ModelState.AddModelError("image", "No file was uploaded.");
                return;
            }
            // Validate the size
            if (Image.Length > 2 * 1024 * 1024) // 2MB
            {
                ModelState.AddModelError("image", "File must be less than 2MB.");
            }

            // Validate the extension
            var extension = Path.GetExtension(Image.FileName).ToLowerInvariant();
            if (extension != ".jpg" && extension != ".jpeg" && extension != ".png")
            {
                ModelState.AddModelError("image", "Only .jpg and .png files are allowed.");
            }
        }

        // Save the Image (from ImageLibrary's Upload page)
        private async Task<string> SaveImageAsync(IFormFile Image)
        {
            // Ensure the uploads folder exists under wwwroot
            var uploadsPath = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsPath);
            var ext = Path.GetExtension(Image.FileName).ToLowerInvariant();
            var fileName = $"{Guid.NewGuid():N}{ext}";
            var filePath = Path.Combine(uploadsPath, fileName);
            // Save the file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await Image.CopyToAsync(stream);
            }
            return "/uploads/" + fileName;
        }
  

        // GET: Notes
        public async Task<IActionResult> Index()
        {
            var notes = await _db.Notes
                .OrderByDescending(p => p.CreatedUtc)
                .ToListAsync();
            return View(notes);
        }

        //GET: Notes/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var note = await _db.Notes.FindAsync(id);
            if (note is null) return NotFound();
            return View(note);
        }

        //GET: Notes/Create
        [Authorize]
        public IActionResult Create() => View();

        //POST: Notes/Create
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Create(Note note, IFormFile? image)
        {
            CheckImage(image);
            if (!ModelState.IsValid) return View(note);

            note.CreatedUtc = DateTime.UtcNow;
            note.ImagePath = _site.EnableImageUploads && image is not null
                ? await SaveImageAsync(image) : null;
            _db.Add(note);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        //GET: Notes/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var note = await _db.Notes.FindAsync(id);
            if (note is null) return NotFound();
            return View(note);
        }

        //POST: /Notes/Edit/5
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Edit(int id, Note form, IFormFile? image)
        {
            CheckImage(image);
            //Filter for bad changes
            if (id != form.Id) return BadRequest();
            if (!ModelState.IsValid) return View(form);

            // Update only the edited fields, so the date and image are kept
            var note = await _db.Notes.FindAsync(id);
            if (note is null) return NotFound();
            note.Title = form.Title;
            note.Body = form.Body;
            if (_site.EnableImageUploads && image is not null)
            {
                note.ImagePath = await SaveImageAsync(image);
            }
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        //GET: /Notes/Delete/5
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            var note = await _db.Notes.FindAsync(id);
            if (note is null) return NotFound();
            return View(note);
        }

        //POST: /Notes/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var note = await _db.Notes.FindAsync(id);
            if (note is not null)
            {
                _db.Notes.Remove(note);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

