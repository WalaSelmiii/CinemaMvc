using CinemaMvc.Data;
using CinemaMvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using CinemaMvc.Services;

namespace CinemaMvc.Controllers
{
    public class MovieController : Controller
    {   private readonly RentalDbContext _rentalDb;
        private readonly ApplicationDbContext _db;
        private readonly ReviewService _reviewService;
        private readonly RentalService _rentalService;
        public MovieController(ApplicationDbContext db, ReviewService reviewService, RentalService rentalService, RentalDbContext rentalDb) {_db = db; _reviewService = reviewService; _rentalService = rentalService; _rentalDb = rentalDb; }

        // GET: /Movie
        public async Task<IActionResult> Index()
        {
        var movies = await _db.Movies
        .Include(m => m.Genre)
        .ToListAsync();

         return View(movies);
        } 

        public async Task<IActionResult> Details(int? id)
{
    if (id == null)
        return NotFound();

    var movie = await _db.Movies
        .Include(m => m.Genre)
        .AsNoTracking()
        .FirstOrDefaultAsync(m => m.Id == id);

    if (movie == null)
        return NotFound();

    var reviews = await _reviewService
    .GetReviewsByMovieIdAsync(movie.Id);

    var averageRating = await _reviewService
    .GetAverageRatingAsync(movie.Id);

    var viewModel = new MovieDetailsViewModel
{
    Movie = movie,
    Reviews = reviews,
    AverageRating = averageRating
};

    var customers = await _rentalDb.Customers
    .AsNoTracking()
    .OrderBy(c => c.Name)
    .ToListAsync();
    ViewBag.CustomersList = customers;

    return View(viewModel);
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> AddReview(
    int movieId,
    int rating,
    string? comment,
    string? tagsText,
    bool spoiler,
    string? language)
{
    if (rating < 1 || rating > 5)
    {
        TempData["ReviewError"] = "Rating must be between 1 and 5.";
        return RedirectToAction(nameof(Details), new { id = movieId });
    }

    var movieExists = await _db.Movies
        .AnyAsync(m => m.Id == movieId);

    if (!movieExists)
        return NotFound();

    var review = new Review
    {
        MovieId = movieId,
        Rating = rating,
        Comment = comment,
        Tags = string.IsNullOrWhiteSpace(tagsText)
            ? new List<string>()
            : tagsText.Split(',')
                .Select(tag => tag.Trim())
                .Where(tag => tag.Length > 0)
                .ToList(),
        Spoiler = spoiler,
        Language = language,
        CreatedAt = DateTime.UtcNow
    };

    await _reviewService.AddReviewAsync(review);

    TempData["ReviewSuccess"] = "Your review was added successfully!";

    return RedirectToAction(nameof(Details), new { id = movieId });
}

[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Rent(int movieId, int customerId)
{
    var error = await _rentalService.RentAsync(movieId, customerId);

    if (error != null)
    {
        TempData["RentalError"] = error;
    }
    else
    {
        TempData["RentalSuccess"] = "Le film a été loué avec succès !";
    }

    return RedirectToAction(nameof(Details), new { id = movieId });
}

      
        public async Task<IActionResult> Create()
        {
            await LoadGenresAsync();
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
        {
            if (!ModelState.IsValid)
            {
                await LoadGenresAsync(movie.GenreId);
                return View(movie);
            }
            movie.IsAvailable = true; 
            _db.Movies.Add(movie);
            await _db.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _db.Movies.FindAsync(id);
            if (movie == null) return NotFound();

            await LoadGenresAsync(movie.GenreId);
            return View(movie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _db.Movies.FindAsync(id);
            if (movie == null) return NotFound();

            // Only Name and GenreId can be updated (protects against over-posting)
            if (await TryUpdateModelAsync(movie, "", m => m.Name, m => m.GenreId))
            {
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await LoadGenresAsync(movie.GenreId);
            return View(movie);
        }

        
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _db.Movies
                .Include(m => m.Genre)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return NotFound();
            return View(movie);
        }

   
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _db.Movies.FindAsync(id);
            if (movie != null)
            {
                _db.Movies.Remove(movie);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadGenresAsync(int? selectedId = null)
        {
            var genres = await _db.Genres
                .AsNoTracking()
                .OrderBy(g => g.Name)
                .ToListAsync();
            ViewBag.Genres = new SelectList(genres, "Id", "Name", selectedId);
        }
        public async Task<IActionResult> Disponibles(
        [FromServices] IMovieService service, int genreId = 1, int page = 1)
        {   
            var movies = await service.GetAvailableByGenreAsync(genreId, page, 2);
            return Json(movies.Select(m => m.Name));
        }
        public async Task<IActionResult> Tries([FromServices] IMovieService service)
        {   
    var movies = await service.GetOrderedAsync();
    return Json(movies.Select(m => new { m.Name, Genre = m.Genre!.Name }));
        }

    public async Task<IActionResult> ParGenreId(
    [FromServices] IMovieService service, int genreId = 1)
    {
    var movies = await service.GetByGenreIdAsync(genreId);
    return Json(movies.Select(m => m.Name));
    }
    public async Task<IActionResult> Stats([FromServices] IMovieService service) =>
    Json(new
    {
        Films = await service.GetMovieListAsync(),
        ParGenre = await service.GetMovieCountByGenreAsync()
    });
    public async Task<IActionResult> Search([FromServices] IMovieService service,
    string? keyword, int? genreId, bool onlyAvailable)
{
    var movies = await service.SearchAsync(keyword, genreId, onlyAvailable);
    return Json(movies.Select(m => m.Name));
}

public async Task<IActionResult> CanDelete(
    [FromServices] IMovieService service, int genreId) =>
    Json(await service.CanDeleteGenreAsync(genreId));
    }
    
}