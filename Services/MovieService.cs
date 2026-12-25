using CinemaMvc.Models;
using CinemaMvc.Repositories;
using Microsoft.EntityFrameworkCore;
using CinemaMvc.Data;
using CinemaMvc.ViewModels;

namespace CinemaMvc.Services;

public class MovieService : IMovieService
{
    private readonly IMovieRepository _movies;
    private readonly IGenericRepository<Genre, ApplicationDbContext> _genres;

    public MovieService(IMovieRepository movies,
    IGenericRepository<Genre, ApplicationDbContext> genres)
{
    _movies = movies;
    _genres = genres;
}

    public Task<List<Movie>> GetByChosenGenreAsync(int genreId) =>
        _movies.GetByGenreAsync(genreId);

    public Task<List<Movie>> GetOrderedAsync() =>
        _movies.Query().Include(m => m.Genre)
            .OrderBy(m => m.Name)
            .ThenBy(m => m.Genre!.Name)
            .ToListAsync();

    public Task<List<Movie>> GetByGenreIdAsync(int genreId) =>
        _movies.FindAsync(m => m.GenreId == genreId);

    public Task<List<Movie>> GetAvailableByGenreAsync(int genreId, int page, int pageSize)
    {
        var query = _movies.Query()
            .Where(m => m.GenreId == genreId && m.IsAvailable)
            .OrderBy(m => m.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize);

        Console.WriteLine(query.ToQueryString());
        return query.ToListAsync();
    }
//5
public Task<List<MovieListItemVm>> GetMovieListAsync() =>
    _movies.Query()
        .Select(m => new MovieListItemVm(m.Name, m.Genre!.Name, m.IsAvailable))
        .ToListAsync();
//6
public async Task<List<GenreCountVm>> GetMovieCountByGenreAsync()
{
    var counts = await _movies.Query()
        .GroupBy(m => m.GenreId)
        .Select(g => new { GenreId = g.Key, Count = g.Count() })
        .ToDictionaryAsync(x => x.GenreId, x => x.Count);

    var genres = await _genres.GetAllAsync();

    return genres
        .Select(g => new GenreCountVm(g.Name, counts.GetValueOrDefault(g.Id)))
        .OrderByDescending(x => x.Count)
        .ToList();
}
// 7: optional filters
public Task<List<Movie>> SearchAsync(string? keyword, int? genreId, bool onlyAvailable)
{
    IQueryable<Movie> query = _movies.Query();

    if (!string.IsNullOrWhiteSpace(keyword))
        query = query.Where(m => m.Name.ToLower().Contains(keyword.ToLower()));

    if (genreId.HasValue)
        query = query.Where(m => m.GenreId == genreId.Value);

    if (onlyAvailable)
        query = query.Where(m => m.IsAvailable);

    return query.ToListAsync();
}

// 8: true only if the genre has no film
public async Task<bool> CanDeleteGenreAsync(int genreId) =>
    !await _movies.Query().AnyAsync(m => m.GenreId == genreId);
}