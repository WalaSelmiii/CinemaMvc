using CinemaMvc.Data;
using CinemaMvc.Models;

namespace CinemaMvc.Repositories;

public interface IMovieRepository : IGenericRepository<Movie, ApplicationDbContext>
{
    Task<List<Movie>> GetByGenreAsync(int genreId);
    Task<List<Movie>> GetAvailableAsync();
}