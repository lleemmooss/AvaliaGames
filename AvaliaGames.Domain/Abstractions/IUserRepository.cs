using AvaliaGames.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AvaliaGames.Domain.Abstractions
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllUsers();

        Task<User> GetUser(int userId);

        Task<User> AddUser(User user);

        Task<User> UpdateUser(User user);

        Task<User> DeleteUser(int userId);

        Task<User> GetUserByUsername(string username);

        Task<IEnumerable<User>> GetUsersByName(string namePart);
    }
}
