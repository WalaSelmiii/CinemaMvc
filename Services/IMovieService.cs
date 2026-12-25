using CinemaMvc.Models;
using CinemaMvc.ViewModels;

namespace CinemaMvc.Services;

public interface IMovieService
{
    Task<List<Movie>> GetByChosenGenreAsync(int genreId);
    Task<List<Movie>> GetOrderedAsync();
    Task<List<Movie>> GetByGenreIdAsync(int genreId);
    Task<List<Movie>> GetAvailableByGenreAsync(int genreId, int page, int pageSize);
    Task<List<MovieListItemVm>> GetMovieListAsync();
    Task<List<GenreCountVm>> GetMovieCountByGenreAsync();
    Task<List<Movie>> SearchAsync(string? keyword, int? genreId, bool onlyAvailable);
    Task<bool> CanDeleteGenreAsync(int genreId);
}