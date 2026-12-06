
using CinemaMvc.Data;
using CinemaMvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

namespace CinemaMvc.Controllers
{
    public class ReviewController : Controller
    {
        private readonly MongoDbContext _reviewDb;
        private readonly ApplicationDbContext _movieDb;

        public ReviewController(
            MongoDbContext reviewDb,
            ApplicationDbContext movieDb)
        {
            _reviewDb = reviewDb;
            _movieDb = movieDb;
        }

        // Display all reviews
        public async Task<IActionResult> Index()
        {
            IReadOnlyList<Review> reviews = Array.Empty<Review>();

            try
            {
                reviews = await _reviewDb.Reviews
                    .Find(_ => true)
                    .SortByDescending(r => r.CreatedAt)
                    .ToListAsync();
            }
            catch (MongoException ex)
            {
                TempData["MongoError"] = ex.InnerException?.Message ?? ex.Message;
            }
            catch (TimeoutException ex)
            {
                TempData["MongoError"] = ex.Message;
            }

            var movies = await _movieDb.Movies
                .AsNoTracking()
                .ToDictionaryAsync(m => m.Id, m => m.Name);

            ViewBag.Movies = movies;
            ViewBag.MongoError = TempData["MongoError"];

            return View(reviews);
        }

        // Create review - GET
        public async Task<IActionResult> Create(int? movieId)
{
    await LoadMoviesAsync(movieId);
    return View(new Review { MovieId = movieId ?? 0 });
}

        // Create review - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("MovieId,Rating,Comment,Spoiler,Language")] Review review,
            string? tagsText)
        {
            if (review.Rating < 1 || review.Rating > 5)
            {
                ModelState.AddModelError(
                    "Rating",
                    "Rating must be between 1 and 5.");
            }

            bool movieExists = await _movieDb.Movies
                .AnyAsync(m => m.Id == review.MovieId);

            if (!movieExists)
            {
                ModelState.AddModelError(
                    "MovieId",
                    "Please select a valid movie.");
            }

            if (ModelState.IsValid)
            {
                review.Tags = string.IsNullOrWhiteSpace(tagsText)
                    ? new List<string>()
                    : tagsText.Split(',')
                        .Select(tag => tag.Trim())
                        .Where(tag => tag.Length > 0)
                        .ToList();

                review.CreatedAt = DateTime.UtcNow;

                try
                {
                    await _reviewDb.Reviews.InsertOneAsync(review);
                    return RedirectToAction(nameof(Index));
                }
                catch (MongoException ex)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        $"Could not save the review to MongoDB: {ex.InnerException?.Message ?? ex.Message}");
                }
                catch (TimeoutException ex)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        $"Could not save the review to MongoDB: {ex.Message}");
                }
            }

            await LoadMoviesAsync(review.MovieId);
            return View(review);
        }

        // Delete review
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            if (!MongoDB.Bson.ObjectId.TryParse(id, out var objectId))
                return NotFound();

            try
            {
                var result = await _reviewDb.Reviews.DeleteOneAsync(
                    r => r.Id == objectId);

                if (result.DeletedCount == 0)
                    return NotFound();
            }
            catch (MongoException ex)
            {
                TempData["MongoError"] = ex.InnerException?.Message ?? ex.Message;
            }
            catch (TimeoutException ex)
            {
                TempData["MongoError"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // Load movie dropdown from SQL Server
        private async Task LoadMoviesAsync(int? selectedId = null)
        {
            var movies = await _movieDb.Movies
                .AsNoTracking()
                .OrderBy(m => m.Name)
                .ToListAsync();

            ViewBag.MoviesList = new SelectList(
                movies,
                "Id",
                "Name",
                selectedId);
        }
    }
}
