using AvaliaGames.Domain.Abstractions;
using AvaliaGames.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaliaGames.Application.Services
{
    public class GameService
    {
        private readonly IUnityOfWork _unityOfWork;

        public GameService(IUnityOfWork unityOfWork)
        {
            _unityOfWork = unityOfWork;
        }

        // Retorna todos os games
        public async Task<IEnumerable<Game>> GetAllGames()
        {
            return await _unityOfWork.GameRepository.GetAllGames();
        }

        // Retorna um game por Id
        public async Task<Game> GetGameById(int id)
        {
            var game = await _unityOfWork.GameRepository.GetGame(id);
            if (game == null)
                throw new KeyNotFoundException($"Game com Id {id} não encontrado.");
            return game;
        }

        // Cria um novo game
        public async Task<Game> CreateGame(Game game)
        {
            if (game == null)
                throw new ArgumentNullException(nameof(game));


            return await _unityOfWork.GameRepository.AddGame(game);
        }

        // Atualiza um game existente
        public async Task<Game> UpdateGame(Game game)
        {
            if (game == null)
                throw new ArgumentNullException(nameof(game));

            var existingPublisher = await _unityOfWork.GameRepository.GetGame(game.Id);
            if (existingPublisher == null)
                throw new KeyNotFoundException($"Game com Id {game.Id} não encontrado.");

            return await _unityOfWork.GameRepository.UpdateGame(game);
        }

        // Deleta um game por Id
        public async Task<Game> DeleteGame(int id)
        {
            var existingGame = await _unityOfWork.GameRepository.GetGame(id);
            if (existingGame == null)
                throw new KeyNotFoundException($"Game com Id {id} não encontrado.");

            return await _unityOfWork.GameRepository.DeleteGame(id);
        }

        public async Task<IEnumerable<Game>> GetGamesByName(string namePart)
        {
            return await _unityOfWork.GameRepository.GetGamesByName(namePart);
        }

    }
}

