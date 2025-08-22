using AvaliaGames.Domain.Abstractions;
using AvaliaGames.Domain.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace AvaliaGames.Infrastructure.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        protected readonly BlogDbContext _blogDbContext;
        public ReviewRepository(BlogDbContext blogDbContext)
        {
            _blogDbContext = blogDbContext;
        }

        public async Task<Review> AddReview(Review review)
        {
            if (review == null)
                throw new InvalidOperationException("Review não encontrada");
            _blogDbContext.Reviews.Add(review);
            await _blogDbContext.SaveChangesAsync();
            return review;
        }

        public async Task<Review> DeleteReview(int reviewId)
        {
            var review = await _blogDbContext.Reviews.FindAsync(reviewId);
            if (review == null)
                throw new InvalidOperationException("Review não encontrada");
            _blogDbContext.Reviews.Remove(review);
            await _blogDbContext.SaveChangesAsync();
            return review;
        }

        public async Task<Review> GetReview(int reviewId)
        {
            var review = await _blogDbContext.Reviews.FindAsync(reviewId);
            if (review == null)
                throw new InvalidOperationException();
            return review;
        }

        public async Task<IEnumerable<Review>> GetAllReviews()
        {
            var reviewList = await _blogDbContext.Reviews.ToListAsync();
            return reviewList ?? Enumerable.Empty<Review>();
        }

        public async Task<Review> UpdateReview(Review review)
        {
            var existingReview = await _blogDbContext.Reviews.FindAsync(review.Id);
            if (existingReview == null)
                throw new InvalidOperationException("Review não encontrada");
            existingReview.GameId = review.GameId;
            existingReview.Comment = review.Comment;
            existingReview.Score = review.Score;
            await _blogDbContext.SaveChangesAsync();
            return existingReview;

        }

        public async Task<IEnumerable<Review>> GetReviewsByGame(string namePart)
        {
            if (string.IsNullOrWhiteSpace(namePart))
                return await GetAllReviews(); // retorna todos se não informar nada

            return await _blogDbContext.Reviews
                .Where(u => u.Game.Title.Contains(namePart))
                .ToListAsync();
        }
    }
}
