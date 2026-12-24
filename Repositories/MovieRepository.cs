using CinemaMvc.Data;
using CinemaMvc.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaMvc.Repositories;

public class MovieRepository : GenericRepository<Movie, ApplicationDbContext>, IMovieRepository
{
    private readonly ApplicationDbContext _db;

    public MovieRepository(ApplicationDbContext db) : base(db)
    {
        _db = db;
    }

    public Task<List<Movie>> GetByGenreAsync(int genreId) =>
        _db.Movies.Include(m => m.Genre)
            .Where(m => m.GenreId == genreId)
            .ToListAsync();

    public Task<List<Movie>> GetAvailableAsync() =>
        _db.Movies.Include(m => m.Genre)
            .Where(m => m.IsAvailable)
            .ToListAsync();
}