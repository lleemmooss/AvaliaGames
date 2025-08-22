using AvaliaGames.Domain.Abstractions;
using AvaliaGames.Domain.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity; 
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Threading.Tasks;

namespace AvaliaGames.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {

        protected readonly BlogDbContext _blogDbContext;
        public UserRepository(BlogDbContext blogDbContext)
        {
            _blogDbContext = blogDbContext;
        }

        public async Task<User> AddUser(User user)
        {
            if (user == null)
                throw new InvalidOperationException("Usuário não encontrado");
            _blogDbContext.Users.Add(user);
            await _blogDbContext.SaveChangesAsync();
            return user;
        }

        public async Task<User> DeleteUser(int userId)
        {
            var user = await _blogDbContext.Users.FindAsync(userId);
            if (user == null)
                throw new InvalidOperationException("Usuário não encontrado");
            _blogDbContext.Users.Remove(user);
            await _blogDbContext.SaveChangesAsync();
            return user;
        }

        public async Task<User> GetUser(int userId)
        {
            var user = await _blogDbContext.Users.FindAsync(userId);
            if (user == null)
                throw new InvalidOperationException();
            return user;
        }

        public async Task<IEnumerable<User>> GetAllUsers()
        {
            var userList = await _blogDbContext.Users.ToListAsync();
            return userList ?? Enumerable.Empty<User>();
        }

        public async Task<User> UpdateUser(User user)
        {
            var existingUser = await _blogDbContext.Users.FindAsync(user.Id);

            if (existingUser == null)
                return null; 

            existingUser.Name = user.Name;
            existingUser.Email = user.Email;
            //existingUser.Role = user.Role;
            existingUser.Password = user.Password;

            await _blogDbContext.SaveChangesAsync();
            return existingUser;
        }

        public async Task<User> GetUserByUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("O username não pode ser nulo ou vazio.", nameof(username));

            return await _blogDbContext.Users
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<IEnumerable<User>> GetUsersByName(string namePart)
        {
            if (string.IsNullOrWhiteSpace(namePart))
                return await GetAllUsers(); // retorna todos se não informar nada

            return await _blogDbContext.Users
                .Where(u => u.Name.Contains(namePart))
                .ToListAsync();
        }
    }


}

