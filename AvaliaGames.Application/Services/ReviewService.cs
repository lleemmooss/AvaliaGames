using AvaliaGames.Domain.Abstractions;
using AvaliaGames.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaliaGames.Application.Services
{
    public class ReviewService
    {
        private readonly IUnityOfWork _unityOfWork;

        public ReviewService(IUnityOfWork unityOfWork)
        {
            _unityOfWork = unityOfWork;
        }

        // Retorna todos as reviews
        public async Task<IEnumerable<Review>> GetAllReviews()
        {
            return await _unityOfWork.ReviewRepository.GetAllReviews();
        }

        // Retorna uma review por Id
        public async Task<Review> GetReviewById(int id)
        {
            var review = await _unityOfWork.ReviewRepository.GetReview(id);
            if (review == null)
                throw new KeyNotFoundException($"Review com Id {id} não encontrado.");
            return review;
        }

        // Cria uma nova review
        public async Task<Review> CreateReview(Review review)
        {
            if (review == null)
                throw new ArgumentNullException(nameof(review));


            return await _unityOfWork.ReviewRepository.AddReview(review);
        }

        // Atualiza uma review existente
        public async Task<Review> UpdateReview(Review review)
        {
            if (review == null)
                throw new ArgumentNullException(nameof(review));

            var existingReview = await _unityOfWork.ReviewRepository.GetReview(review.Id);
            if (existingReview == null)
                throw new KeyNotFoundException($"Review com Id {review.Id} não encontrado.");

            return await _unityOfWork.ReviewRepository.UpdateReview(review);
        }

        // Deleta uma review por Id
        public async Task<Review> DeleteReview(int id)
        {
            var existingReview = await _unityOfWork.ReviewRepository.GetReview(id);
            if (existingReview == null)
                throw new KeyNotFoundException($"Review com Id {id} não encontrado.");

            return await _unityOfWork.ReviewRepository.DeleteReview(id);
        }

        public async Task<IEnumerable<Review>> GetReviewsByGame(string namePart)
        {
            return await _unityOfWork.ReviewRepository.GetReviewsByGame(namePart);
        }
    }
}
