
using CinemaMvc.Data;
using CinemaMvc.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaMvc.Services;

public class RentalService
{
    private readonly ApplicationDbContext _movieDb;
    private readonly RentalDbContext _rentalDb;

    public RentalService(
        ApplicationDbContext movieDb,
        RentalDbContext rentalDb)
    {
        _movieDb = movieDb;
        _rentalDb = rentalDb;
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
}
