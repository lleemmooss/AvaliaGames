using AvaliaGames.Domain.Abstractions;
using AvaliaGames.Domain.Models;
using AvaliaGames.UtilLibrary;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AvaliaGames.Application.Services
{
    public class UserService
    {
        private readonly IUnityOfWork _unityOfWork;

        public UserService(IUnityOfWork unityOfWork)
        {
            _unityOfWork = unityOfWork;
        }

        // Retorna todos os usuários
        public async Task<IEnumerable<User>> GetAllUsers()
        {
            return await _unityOfWork.UserRepository.GetAllUsers();
        }

        // Retorna um usuário por Id
        public async Task<User> GetUserById(int id)
        {
            var user = await _unityOfWork.UserRepository.GetUser(id);
            if (user == null)
                throw new KeyNotFoundException($"Usuário com Id {id} não encontrado.");
            return user;
        }

        // Cria um novo usuário
        public async Task<User> CreateUser(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            // Aplica hash na senha antes de salvar
            if (!string.IsNullOrWhiteSpace(user.Password))
            {
                user.Password = PasswordHelper.HashPassword(user.Password);
            }

            return await _unityOfWork.UserRepository.AddUser(user);
        }

        // Atualiza um usuário existente
        public async Task<User> UpdateUser(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            var existingUser = await _unityOfWork.UserRepository.GetUser(user.Id);
            if (existingUser == null)
                throw new KeyNotFoundException($"Usuário com Id {user.Id} não encontrado.");

            // Se a senha foi alterada, aplica o hash
            if (!string.IsNullOrWhiteSpace(user.Password) && user.Password != existingUser.Password)
            {
                user.Password = PasswordHelper.HashPassword(user.Password);
            }

            return await _unityOfWork.UserRepository.UpdateUser(user);
        }

        // Deleta um usuário por Id
        public async Task<User> DeleteUser(int id)
        {
            var existingUser = await _unityOfWork.UserRepository.GetUser(id);
            if (existingUser == null)
                throw new KeyNotFoundException($"Usuário com Id {id} não encontrado.");

            return await _unityOfWork.UserRepository.DeleteUser(id);
        }

        public async Task<User> GetUserByUsername(string username)
        {
            var user = await _unityOfWork.UserRepository.GetUserByUsername(username);
            return user;
        }

        public async Task<User> Authenticate(string username, string password)
        {
            var user = await _unityOfWork.UserRepository.GetUserByUsername(username);
            if (user == null)
                return null;

            // Verifica a senha com hash
            bool isValid = PasswordHelper.VerifyPassword(password, user.Password);
            if (!isValid)
                return null;

            return user;
        }

        public async Task<IEnumerable<User>> GetUsersByName(string namePart)
        {
            return await _unityOfWork.UserRepository.GetUsersByName(namePart);
        }

        public async Task<User> UpdatePassword(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            var existingUser = await _unityOfWork.UserRepository.GetUser(user.Id);
            if (existingUser == null)
                throw new KeyNotFoundException($"Usuário com Id {user.Id} não encontrado.");

            // Sempre re-hasheia a nova senha
            if (!string.IsNullOrWhiteSpace(user.Password))
            {
                user.Password = PasswordHelper.HashPassword(user.Password);
            }

            return await _unityOfWork.UserRepository.UpdateUser(user);
        }
    }
}
