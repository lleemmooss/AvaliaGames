using AvaliaGames.Application.Dtos.User;
using AvaliaGames.Application.Services;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using AvaliaGames.Application.Services;
using System.Threading.Tasks;
using System.Web.Http;
using AvaliaGames.Domain.Models;
using AvaliaGames.Domain.Enums;
using System.Security.Claims;

namespace AvaliaGames.Controllers
{
    [RoutePrefix("api/login")]
    public class LoginController : ApiController
    {
        private readonly UserService _userService;

        public LoginController(UserService userService)
        {
            _userService = userService;
        }

        [HttpPost]
        [Route("")]
        public async Task<IHttpActionResult> Authenticate(LoginRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest("Username e password são obrigatórios.");

            // Usa o método Authenticate do UserService
            var user = await _userService.Authenticate(request.Username, request.Password);
            if (user == null)
                return Unauthorized();

            var claims = new[]
                {
                    new Claim("username", user.Username),
                    new Claim(ClaimTypes.Role, user.Role.ToString()),
                    new Claim("Id", user.Id.ToString()) // opcional, se quiser usar Id futuramente
                };
            // Gera o token JWT usando o TokenService
            var token = TokenService.GenerateToken(user.Username, user.Role, user.Id);

            var response = new LoginResponse
            {
                Token = token,
                Role = user.Role,
                UserId = user.Id,
                Username = user.Username
            };

            return Ok(response);
        }

        [HttpPost]
        [Route("change")]
        public async Task<IHttpActionResult> ChangePassword(ChangePasswordRequest request)
        {
            if (request == null ||
                string.IsNullOrWhiteSpace(request.Username) ||
                string.IsNullOrWhiteSpace(request.Password) ||
                string.IsNullOrWhiteSpace(request.newPassword))
            {
                return BadRequest("Username, senha atual e nova senha são obrigatórios.");
            }

            // Autentica o usuário com username + senha antiga
            var user = await _userService.Authenticate(request.Username, request.Password);
            if (user == null)
                return Unauthorized();

            user.Password = request.newPassword;
            await _userService.UpdateUser(user);

            return Ok(new ChangePasswordResponse
            {
                Username = user.Username,
                Message = "Senha alterada com sucesso!"
            });
        }

        [HttpPost]
        [Route("register")]
        public async Task<IHttpActionResult> RegisterUser(RegisterUserRequest request)
        {
            var existingUser = await _userService.GetUserByUsername(request.Username);
            if (existingUser != null)
                throw new InvalidOperationException("Este username já está em uso.");

            var user = new User
            {
                Username = request.Username,
                Password = request.Password,
                Name = request.Name,
                Email = request.Email,
                Role = UserRole.CommonUser
            };

            var createdUser = await _userService.CreateUser(user);

            var response = new RegisterUserResponse
            {
                Id = createdUser.Id,
                Username = createdUser.Username,
                Name = createdUser.Name,
                Email = createdUser.Email,
                Role = createdUser.Role
            };

            return CreatedAtRoute("", new { id = response.Id }, response);
        }
    }
}