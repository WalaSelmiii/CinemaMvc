
using CinemaMvc.Data;
using CinemaMvc.Models;
using Microsoft.EntityFrameworkCore;
using CinemaMvc.Repositories;
using CinemaMvc.ViewModels;

namespace CinemaMvc.Services;

public class RentalService : IRentalService
{
    private readonly ApplicationDbContext _movieDb;
    private readonly RentalDbContext _rentalDb;
    private readonly IMovieRepository _movies;
    private readonly IGenericRepository<Rental, RentalDbContext> _rentals;
    private readonly IGenericRepository<Customer, RentalDbContext> _customers;

    public RentalService(ApplicationDbContext movieDb, RentalDbContext rentalDb,
        IMovieRepository movies,
        IGenericRepository<Rental, RentalDbContext> rentals,
        IGenericRepository<Customer, RentalDbContext> customers)
    {
        _movieDb = movieDb;
        _rentalDb = rentalDb;
        _movies = movies;
        _rentals = rentals;
        _customers = customers;
    }

    public async Task<string?> RentAsync(int movieId, int customerId)
    {
        // Chercher le film
        var movie = await _movieDb.Movies
            .FirstOrDefaultAsync(m => m.Id == movieId);

        if (movie == null)
            return "Film introuvable.";

        // Vérifier la disponibilité
        if (!movie.IsAvailable)
            return "Ce film n'est pas disponible.";

        // Vérifier le client
        if (customerId <= 0)
            return "Veuillez sélectionner un client.";

        var customerExists = await _rentalDb.Customers
            .AnyAsync(c => c.Id == customerId);

        if (!customerExists)
            return "Client introuvable.";

        // Créer la location
        var rental = new Rental
        {
            MovieId = movieId,
            CustomerId = customerId,
            RentedAt = DateTime.Now
        };

        _rentalDb.Rentals.Add(rental);

        await _rentalDb.SaveChangesAsync();

        // Rendre le film indisponible
        movie.IsAvailable = false;

        try
        {
            await _movieDb.SaveChangesAsync();
        }
        catch
        {
            // Annuler la location si la mise à jour échoue
            _rentalDb.Rentals.Remove(rental);
            await _rentalDb.SaveChangesAsync();

            return "Impossible de mettre à jour la disponibilité du film.";
        }

        return null;
    }
    // 9
public Task<List<Rental>> GetLastRentalsAsync(int customerId, int n) =>
    _rentals.Query()
        .Where(r => r.CustomerId == customerId)
        .OrderByDescending(r => r.RentedAt)
        .Take(n)
        .ToListAsync();

// 10
public async Task<List<MovieRentCountVm>> GetMostRentedMoviesAsync(int top)
{
    var counts = await _rentals.Query()
        .GroupBy(r => r.MovieId)
        .Select(g => new { MovieId = g.Key, Count = g.Count() })
        .OrderByDescending(x => x.Count)
        .Take(top)
        .ToListAsync();

    var ids = counts.Select(x => x.MovieId).ToList();
    var titles = await _movies.Query()
        .Where(m => ids.Contains(m.Id))
        .ToDictionaryAsync(m => m.Id, m => m.Name);

    return counts
        .Select(x => new MovieRentCountVm(
            titles.GetValueOrDefault(x.MovieId, "Film supprimé"), x.Count))
        .ToList();
}

// 11
public async Task<List<Movie>> GetNeverRentedMoviesAsync()
{
    var rentedIds = await _rentals.Query()
        .Select(r => r.MovieId).Distinct().ToListAsync();

    return await _movies.Query()
        .Where(m => !rentedIds.Contains(m.Id))
        .ToListAsync();
}

// 12
public async Task<double> GetAverageRentalsPerCustomerAsync()
{
    var counts = await _customers.Query()
        .Select(c => c.Rentals.Count())
        .ToListAsync();

    return counts.Count == 0 ? 0 : counts.Average();
}
public async Task<List<RentalHistoryVm>> GetRentalHistoryAsync(int customerId)
{
    // Requête 1 : les locations (base Rental)
    var rentals = await _rentals.Query()
        .Where(r => r.CustomerId == customerId)
        .OrderByDescending(r => r.RentedAt)
        .ToListAsync();

    // Requête 2 : les titres (base Catalogue)
    var ids = rentals.Select(r => r.MovieId).Distinct().ToList();
    var titles = await _movies.Query()
        .Where(m => ids.Contains(m.Id))
        .ToDictionaryAsync(m => m.Id, m => m.Name);

    // Association en mémoire
    return rentals
        .Select(r => new RentalHistoryVm(
            titles.GetValueOrDefault(r.MovieId, "Film supprimé"), r.RentedAt))
        .ToList();
}
}
