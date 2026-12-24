using CinemaMvc.Data;
using CinemaMvc.Models;
using MongoDB.Driver;

namespace CinemaMvc.Repositories;

public class ReviewRepository : IReviewRepository
{
    private readonly MongoDbContext _db;

    public ReviewRepository(MongoDbContext db)
    {
        _db = db;
    }

    public Task<List<Review>> GetByMovieAsync(int movieId) =>
        _db.Reviews.Find(r => r.MovieId == movieId)
            .SortByDescending(r => r.CreatedAt)
            .ToListAsync();

    public Task AddAsync(Review review) => _db.Reviews.InsertOneAsync(review);
}