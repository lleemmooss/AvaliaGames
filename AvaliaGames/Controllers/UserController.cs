using AvaliaGames.Application.Dtos.User;
using AvaliaGames.Application.Dtos;
using AvaliaGames.Application.Services;
using AvaliaGames.Domain.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;
using AvaliaGames.Domain.Abstractions;
using System;
using Microsoft.Ajax.Utilities;
using AvaliaGames.Domain.Enums;
using AvaliaGames.Web.Filters;


namespace AvaliaGames.Web.Controllers
{
    [RoutePrefix("api/users")]
    [SetDbContextUserFilter]
    [JwtAuthorize(UserRole.Admin)] // Apenas Admins podem acessar todas as ações
    public class UserController : ApiController
    {
        private readonly UserService _userService;
        
        public UserController(UserService userService)
        {
            _userService = userService;
        }

        // GET api/users
        [HttpGet]
        [Route("")]
        public async Task<IHttpActionResult> GetAll()
        {
            var users = await _userService.GetAllUsers();
            var response = users.Select(u => new UserResponse
            {
                Id = u.Id,
                Username = u.Username,
                Name = u.Name,
                Email = u.Email,
                Role = u.Role
            });

            return Ok(response);
        }

        // GET api/users/{id}
        [HttpGet]
        [Route("{id:int}")]
        public async Task<IHttpActionResult> GetById(int id)
        {
            var user = await _userService.GetUserById(id);
            var response = new UserResponse
            {
                Id = user.Id,
                Username = user.Username,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role
            };

            return Ok(response);
        }

        // POST api/users
        [HttpPost]
        [SetDbContextUserFilter]
        [Route("")]
        public async Task<IHttpActionResult> Create(UserCreateRequest request)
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
                Role = request.Role
            };

            var createdUser = await _userService.CreateUser(user);

            var response = new UserResponse
            {
                Id = createdUser.Id,
                Username = createdUser.Username,
                Name = createdUser.Name,
                Email = createdUser.Email,
                Role = createdUser.Role
            };

            return CreatedAtRoute("", new { id = response.Id }, response);
        }

        // PUT api/users/{id}
        [HttpPut]
        [SetDbContextUserFilter]
        [Route("{id:int}")]
        public async Task<IHttpActionResult> Update(int id, [FromBody] UserUpdateRequest request)
        {
            if (id != request.Id)
                return BadRequest("ID do usuário inválido.");

            var user = new User
            {
                Id = request.Id,
                Name = request.Name,
                Email = request.Email,
                Password = request.Password
                
            };

            var updatedUser = await _userService.UpdateUser(user);

            var response = new UserResponse
            {
                Id = updatedUser.Id,
                Username = updatedUser.Username,
                Name = updatedUser.Name,
                Email = updatedUser.Email,
                Role = updatedUser.Role
            };

            return Ok(response);
        }

        // DELETE api/users/{id}
        [HttpDelete]
        [SetDbContextUserFilter]
        [Route("{id:int}")]
        public async Task<IHttpActionResult> Delete(int id)
        {
            var deletedUser = await _userService.DeleteUser(id);

            var response = new UserResponse
            {
                Id = deletedUser.Id,
                Username = deletedUser.Username,
                Name = deletedUser.Name,
                Email = deletedUser.Email,
                Role = deletedUser.Role
            };

            return Ok(response);
        }

        // GET api/users/search?name=...
        [HttpGet]
        [Route("search")]
        public async Task<IHttpActionResult> Search([FromUri] string name)
        {
            var users = await _userService.GetUsersByName(name);
            var response = users.Select(u => new UserResponse
            {
                Id = u.Id,
                Username = u.Username,
                Name = u.Name,
                Email = u.Email,
                Role = u.Role
            });

            return Ok(response);
        }
    }
}
