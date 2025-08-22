using AvaliaGames.Application.Dtos.Game;
using AvaliaGames.Application.Dtos.Publisher;
using AvaliaGames.Application.Dtos.User;
using AvaliaGames.Application.Services;
using AvaliaGames.Domain.Enums;
using AvaliaGames.Domain.Models;
using AvaliaGames.Web.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;


namespace AvaliaGames.Controllers
{
    [RoutePrefix("api/games")]
    
    public class GameController : ApiController
    {
        private readonly GameService _gameService;

        public GameController(GameService gameService)
        {
            _gameService = gameService;
        }

        // GET api/games
        [HttpGet]
        [Route("")]

        public async Task<IHttpActionResult> GetAll()
        {
            var games = await _gameService.GetAllGames();
            var response = games.Select(g => new GameResponse
            {
                Id = g.Id,
                PublisherId = g.PublisherId,
                Publisher = g.Publisher,
                Title = g.Title,
                Genre = g.Genre,
                Description = g.Description,
                DateRelease = g.DateRelease,
                Photo = g.Photo
                
            });

            return Ok(response);
        }

        // GET api/game/{id}
        [HttpGet]
        [Route("{id:int}")]
        public async Task<IHttpActionResult> GetById(int id)
        {
            var game = await _gameService.GetGameById(id);
            var response = new GameResponse
            {
                Id = game.Id,
                PublisherId = game.PublisherId,
                Title = game.Title,
                Genre = game.Genre,
                Description = game.Description,
                DateRelease = game.DateRelease,
                Photo = game.Photo
            };

            return Ok(response);
        }

        // POST api/game
        [HttpPost]
        [Route("")]
        [SetDbContextUserFilter]
        [JwtAuthorize(UserRole.Admin)] // Apenas Admins podem acessar todas as ações
        public async Task<IHttpActionResult> Create(GameCreateRequest request)
        {

            var game = new Game
            {
                PublisherId = request.PublisherId,
                Title = request.Title,
                Genre = request.Genre,
                Description = request.Description,
                DateRelease = request.DateRelease,
                Photo = request.Photo
            };

            var createdGame = await _gameService.CreateGame(game);

            var response = new GameResponse
            {
                Id = createdGame.Id,
                PublisherId = createdGame.PublisherId,
                Title = createdGame.Title,
                Genre = createdGame.Genre,
                Description = createdGame.Description,
                DateRelease = createdGame.DateRelease,
                Photo = createdGame.Photo
            };

            return CreatedAtRoute("", new { id = response.Id }, response);
        }

        // PUT api/games/{id}
        [HttpPut]
        [Route("{id:int}")]
        [SetDbContextUserFilter]
        [JwtAuthorize(UserRole.Admin)] // Apenas Admins podem acessar todas as ações
        public async Task<IHttpActionResult> Update(int id, GameUpdateRequest request)
        {
            if (id != request.Id)
                return BadRequest("ID do publisher inválido.");

            var game = new Game
            {
                Id = request.Id,
                PublisherId = request.PublisherId,
                Title = request.Title,
                Genre = request.Genre,
                Description = request.Description,
                DateRelease = request.DateRelease,
                Photo = request.Photo


            };

            var updatedGame = await _gameService.UpdateGame(game);

            var response = new GameResponse
            {
                Id = updatedGame.Id,
                PublisherId = updatedGame.PublisherId,
                Title = updatedGame.Title,
                Genre = updatedGame.Genre,
                Description = updatedGame.Description,
                DateRelease = updatedGame.DateRelease,
                Photo = updatedGame.Photo
            };

            return Ok(response);
        }

        // DELETE api/games/{id}
        [HttpDelete]
        [Route("{id:int}")]
        [SetDbContextUserFilter]
        [JwtAuthorize(UserRole.Admin)] // Apenas Admins podem acessar todas as ações
        public async Task<IHttpActionResult> Delete(int id)
        {
            var deletedGame = await _gameService.DeleteGame(id);

            var response = new GameResponse
            {
                Id = deletedGame.Id,
                PublisherId = deletedGame.PublisherId,
                Title = deletedGame.Title,
                Genre = deletedGame.Genre,
                Description = deletedGame.Description,
                DateRelease = deletedGame.DateRelease,
                Photo = deletedGame.Photo
            };

            return Ok(response);
        }

        // GET api/games/search?name=...
        [HttpGet]
        [Route("search")]
        public async Task<IHttpActionResult> Search([FromUri] string name)
        {
            var games = await _gameService.GetGamesByName(name);
            var response = games.Select(g => new GameResponse
            {
                Id = g.Id,
                PublisherId = g.PublisherId,
                Publisher = g.Publisher,
                Title = g.Title,
                Genre = g.Genre,
                Description = g.Description,
                DateRelease = g.DateRelease,
                Photo = g.Photo

            });

            return Ok(response);
        }
    }
}