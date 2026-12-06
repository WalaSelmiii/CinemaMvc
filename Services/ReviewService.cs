
using CinemaMvc.Data;
using CinemaMvc.Models;
using MongoDB.Driver;

namespace CinemaMvc.Services
{
    public class ReviewService
    {
        private readonly MongoDbContext _reviewDb;

        public ReviewService(MongoDbContext reviewDb)
        {
            _reviewDb = reviewDb;
        }

        // 1. Get all reviews for a specific movie
        public async Task<List<Review>> GetReviewsByMovieIdAsync(int movieId)
        {
            return await _reviewDb.Reviews
                .Find(r => r.MovieId == movieId)
                .SortByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        // 2. Add a new review
        public async Task AddReviewAsync(Review review)
        {
            review.CreatedAt = DateTime.UtcNow;

            await _reviewDb.Reviews.InsertOneAsync(review);
        }

        // 3. Calculate the average rating
        public async Task<double> GetAverageRatingAsync(int movieId)
        {
            var reviews = await _reviewDb.Reviews
                .Find(r => r.MovieId == movieId)
                .ToListAsync();

            if (reviews.Count == 0)
                return 0;

            return reviews.Average(r => r.Rating);
        }
    }
}
