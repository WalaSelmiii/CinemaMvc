using CinemaMvc.Data;
using CinemaMvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CinemaMvc.Services;

namespace CinemaMvc.Controllers
{
    public class RentalController : Controller
    {
        private readonly RentalDbContext _db;
        private readonly ApplicationDbContext _appDb;

        public RentalController(RentalDbContext db, ApplicationDbContext appDb)
        {
            _db = db;
            _appDb = appDb;
        }

       public async Task<IActionResult> Index()
{
  var rentals = await _db.Rentals
        .Include(r => r.Customer)
        .AsNoTracking()
        .ToListAsync();

    var movies = await _appDb.Movies
        .AsNoTracking()
        .ToDictionaryAsync(m => m.Id, m => m.Name);

    ViewBag.Movies = movies;

    return View(rentals);
}

        public async Task<IActionResult> Create()
        {
            await LoadDropdownsAsync();
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
    [Bind("CustomerId,MovieId,RentedAt")] Rental rental)
{
    // Check customer
    bool customerExists = await _db.Customers
        .AnyAsync(c => c.Id == rental.CustomerId);

    if (!customerExists)
        ModelState.AddModelError("CustomerId", "Invalid customer.");

    // Get the selected movie
    var movie = await _appDb.Movies
        .FirstOrDefaultAsync(m => m.Id == rental.MovieId);

    if (movie == null)
        ModelState.AddModelError("MovieId", "Movie not found.");

    else if (!movie.IsAvailable)
        ModelState.AddModelError("MovieId", "This movie is already rented.");

    if (ModelState.IsValid)
    {
        // Create rental
        _db.Rentals.Add(rental);
        try
        {
            await _db.SaveChangesAsync();

            // Mark movie as unavailable
            movie!.IsAvailable = false;
            await _appDb.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        catch
        {
            _db.Rentals.Remove(rental);
            await _db.SaveChangesAsync();
            movie!.IsAvailable = true;
            await _appDb.SaveChangesAsync();
            ModelState.AddModelError(string.Empty, "The rental could not be created.");
        }
    }

    await LoadDropdownsAsync(rental.CustomerId, rental.MovieId);
    return View(rental);
}
        private async Task LoadDropdownsAsync(
    int? selectedCustomer = null,
    int? selectedMovie = null)
{
    var customers = await _db.Customers
        .AsNoTracking()
        .OrderBy(c => c.Name)
        .ToListAsync();

    var movies = await _appDb.Movies
        .Where(m => m.IsAvailable == true)
        .AsNoTracking()
        .OrderBy(m => m.Name)
        .ToListAsync();

    ViewBag.Customers = new SelectList(
        customers, "Id", "Name", selectedCustomer);

    ViewBag.Movies = new SelectList(
        movies, "Id", "Name", selectedMovie);
}
    // GET: Rental/Delete/5
public async Task<IActionResult> Delete(int? id)
{
    if (id == null) return NotFound();

    var rental = await _db.Rentals
        .Include(r => r.Customer)
        .AsNoTracking()
        .FirstOrDefaultAsync(r => r.Id == id);

    if (rental == null) return NotFound();

    return View(rental);
}

// POST: Rental/Delete
[HttpPost, ActionName("Delete")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteConfirmed(int id)
{
    var rental = await _db.Rentals.FindAsync(id);

    if (rental == null) return NotFound();

    // Find the rented movie
    var movie = await _appDb.Movies
        .FirstOrDefaultAsync(m => m.Id == rental.MovieId);

    // Make the movie available again
    if (movie != null)
    {
        movie.IsAvailable = true;
        await _appDb.SaveChangesAsync();
    }

    // Delete the rental
    _db.Rentals.Remove(rental);
    await _db.SaveChangesAsync();

    return RedirectToAction(nameof(Index));
}
public async Task<IActionResult> Stats(
    [FromServices] IRentalService service, int customerId = 2) =>
    Json(new
    {
        Dernieres = (await service.GetLastRentalsAsync(customerId, 3))
            .Select(r => new { r.MovieId, r.RentedAt }),
        PlusLoues = await service.GetMostRentedMoviesAsync(3),
        JamaisLoues = (await service.GetNeverRentedMoviesAsync()).Select(m => m.Name),
        Moyenne = await service.GetAverageRentalsPerCustomerAsync()
    });
    public async Task<IActionResult> Historique(
    [FromServices] IRentalService service, int customerId = 1) =>
    Json(await service.GetRentalHistoryAsync(customerId));
    }
}



