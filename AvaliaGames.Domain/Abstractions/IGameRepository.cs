using AvaliaGames.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaliaGames.Domain.Abstractions
{
    public interface IGameRepository
    {
        Task<IEnumerable<Game>> GetAllGames();

        Task<Game> GetGame(int gameId);

        Task<Game> AddGame(Game game);

        Task<Game> UpdateGame(Game game);

        Task<Game> DeleteGame(int gameId);

        Task<IEnumerable<Game>> GetGamesByName(string namePart);


    }
}
