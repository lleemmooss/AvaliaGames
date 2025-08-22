using AvaliaGames.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaliaGames.Domain.Abstractions
{
    public interface IReviewRepository
    {
        Task<IEnumerable<Review>> GetAllReviews();

        Task<Review> GetReview(int reviewId);

        Task<Review> AddReview(Review review);

        Task<Review> UpdateReview(Review review);

        Task<Review> DeleteReview(int reviewId);

        Task<IEnumerable<Review>> GetReviewsByGame(string namePart);
    }
}
