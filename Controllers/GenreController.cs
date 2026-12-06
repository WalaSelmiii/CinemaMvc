
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CinemaMvc.Data;
using CinemaMvc.Models;

namespace CinemaMvc.Controllers
{
    public class GenreController : Controller
    {
        private readonly ApplicationDbContext _db;

        public GenreController(ApplicationDbContext db)
        {
            _db = db;
        }

        // READ
        public async Task<IActionResult> Index()
        {
            return View(await _db.Genres
                .AsNoTracking()
                .ToListAsync());
        }

        // CREATE - GET
        public IActionResult Create()
        {
            return View();
        }

        // CREATE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Name")] Genre genre)
        {
            if (!ModelState.IsValid)
                return View(genre);

            _db.Genres.Add(genre);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        
        // EDIT - GET
        public async Task<IActionResult> Edit(int? id)
        {
        if (id == null)
            return NotFound();

        var genre = await _db.Genres.FindAsync(id);

        if (genre == null)
            return NotFound();

            return View(genre);
        }

         // EDIT - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] Genre genre)
        {
        if (id != genre.Id)
            return NotFound();

        if (!ModelState.IsValid)
            return View(genre);

        _db.Genres.Update(genre);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
        }

        // DELETE - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var genre = await _db.Genres.FindAsync(id);

            if (genre == null)
                return NotFound();

            // Check whether a movie uses this genre
            bool isUsed = await _db.Movies
                .AnyAsync(m => m.GenreId == id);

            if (isUsed)
            {
                TempData["ErrorMessage"] =
                    "This genre cannot be deleted because it is used by a movie.";

                return RedirectToAction(nameof(Index));
            }

            _db.Genres.Remove(genre);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
