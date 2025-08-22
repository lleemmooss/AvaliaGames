using AvaliaGames.Domain.Abstractions;
using AvaliaGames.Domain.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace AvaliaGames.Infrastructure.Repositories
{
    public class GameRepository : IGameRepository
    {
        protected readonly BlogDbContext _blogDbContext;
        public GameRepository(BlogDbContext blogDbContext)
        {
            _blogDbContext = blogDbContext;
        }

        public async Task<Game> AddGame(Game game)
        {
            if (game == null)
                throw new InvalidOperationException("Game não encontrado");
            _blogDbContext.Games.Add(game);
            await _blogDbContext.SaveChangesAsync();
            return game;
        }

        public async Task<Game> DeleteGame(int gameId)
        {
            var game = await _blogDbContext.Games.FindAsync(gameId);
            if (game == null)
                throw new InvalidOperationException("Game não encontrado");
            _blogDbContext.Games.Remove(game);
            await _blogDbContext.SaveChangesAsync();
            return game;
        }

        public async Task<Game> GetGame(int gameId)
        {
            var game = await _blogDbContext.Games.FindAsync(gameId);
            if (game == null)
                throw new InvalidOperationException("Game não encontrado");
            return game;
        }

        public async Task<IEnumerable<Game>> GetAllGames()
        {
            var gameList = await _blogDbContext.Games.ToListAsync();
            return gameList ?? Enumerable.Empty<Game>();
        }

        public async Task<Game> UpdateGame(Game game)
        {
            var existingGame = await _blogDbContext.Games.FindAsync(game.Id);
            if (existingGame == null)
                throw new InvalidOperationException("Game não encontrado");
            existingGame.Title = game.Title;
            existingGame.PublisherId = game.PublisherId;
            existingGame.Genre = game.Genre;
            existingGame.Description = game.Description;
            existingGame.Photo = game.Photo;
            await _blogDbContext.SaveChangesAsync();
            return existingGame;

        }

        public async Task<IEnumerable<Game>> GetGamesByName(string namePart)
        {
            if (string.IsNullOrWhiteSpace(namePart))
                return await GetAllGames(); // retorna todos se não informar nada

            return await _blogDbContext.Games
                .Where(u => u.Title.Contains(namePart))
                .ToListAsync();
        }
    }
}

