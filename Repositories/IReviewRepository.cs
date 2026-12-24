using CinemaMvc.Models;

namespace CinemaMvc.Repositories;

public interface IReviewRepository
{
    Task<List<Review>> GetByMovieAsync(int movieId);
    Task AddAsync(Review review);
}