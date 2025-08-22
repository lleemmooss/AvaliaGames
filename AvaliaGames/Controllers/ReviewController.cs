using AvaliaGames.Application.Dtos.Game;
using AvaliaGames.Application.Dtos.Review;
using AvaliaGames.Application.Services;
using AvaliaGames.Domain.Enums;
using AvaliaGames.Domain.Models;
using AvaliaGames.Web.Filters;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;


namespace AvaliaGames.Controllers
{
    [RoutePrefix("api/review")]
    
    public class ReviewController : ApiController
    {
        private readonly ReviewService _reviewService;

        public ReviewController(ReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        // GET api/review
        [HttpGet]
        [Route("")]
        public async Task<IHttpActionResult> GetAll()
        {
            var reviews = await _reviewService.GetAllReviews();
            var response = reviews.Select(r => new ReviewResponse
            {
                Id = r.Id,
                GameId = r.GameId,
                Game = r.Game,
                UserId = r.UserId,
                User = r.User,
                Comment = r.Comment,
                Score = r.Score

            });

            return Ok(response);
        }

        // GET api/review/{id}
        [HttpGet]
        [Route("{id:int}")]
        public async Task<IHttpActionResult> GetById(int id)
        {
            var review = await _reviewService.GetReviewById(id);
            var response = new ReviewResponse
            {
                Id = review.Id,
                GameId = review.GameId,
                UserId = review.UserId,
                Comment = review.Comment,
                Score = review.Score
            };

            return Ok(response);
        }

        // POST api/review
        [HttpPost]
        [Route("")]
        [SetDbContextUserFilter]
        public async Task<IHttpActionResult> Create(ReviewCreateRequest request)
        {

            var review = new Review
            {
                GameId = request.GameId,
                UserId = request.UserId,
                Comment = request.Comment,
                Score = request.Score
            };

            var createdReview = await _reviewService.CreateReview(review);

            var response = new ReviewResponse
            {
                Id = createdReview.Id,
                GameId = createdReview.GameId,
                Game = createdReview.Game,
                UserId = createdReview.UserId,
                User = createdReview.User,
                Comment = createdReview.Comment,
                Score = createdReview.Score
            };

            return CreatedAtRoute("", new { id = response.Id }, response);
        }

        // PUT api/review/{id}
        [HttpPut]
        [Route("{id:int}")]
        [SetDbContextUserFilter]
        public async Task<IHttpActionResult> Update(int id, ReviewUpdateRequest request)
        {
            if (id != request.Id)
                return BadRequest("ID do review inválido.");

            var review = new Review
            {
                Id = request.Id,
                GameId = request.GameId,
                UserId = request.UserId,
                Comment = request.Comment,
                Score = request.Score

            };

            var updatedReview = await _reviewService.UpdateReview(review);

            var response = new ReviewResponse
            {
                Id = updatedReview.Id,
                GameId = updatedReview.GameId,
                UserId = updatedReview.UserId,
                Comment = updatedReview.Comment,
                Score = updatedReview.Score
            };

            return Ok(response);
        }

        // DELETE api/review/{id}
        [HttpDelete]
        [Route("{id:int}")]
        [SetDbContextUserFilter]
        public async Task<IHttpActionResult> Delete(int id)
        {
            var deletedGame = await _reviewService.DeleteReview(id);

            var response = new ReviewResponse
            {
                Id = deletedGame.Id,
                GameId = deletedGame.GameId,
                UserId = deletedGame.UserId,
                Comment = deletedGame.Comment,
                Score = deletedGame.Score
            };

            return Ok(response);
        }

        // GET api/review/search?name=...
        [HttpGet]
        [Route("search")]
        public async Task<IHttpActionResult> Search([FromUri] string name)
        {
            var reviews = await _reviewService.GetReviewsByGame(name);
            var response = reviews.Select(r => new ReviewResponse
            {
                Id = r.Id,
                GameId = r.GameId,
                Game = r.Game,
                UserId = r.UserId,
                User = r.User,
                Comment = r.Comment,
                Score = r.Score

            });

            return Ok(response);
        }
    }
}
