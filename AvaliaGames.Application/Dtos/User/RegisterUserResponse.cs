using AvaliaGames.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaliaGames.Application.Dtos.User
{
    public class RegisterUserResponse
    {
        public int Id { get; set; } 
        public string Username { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public UserRole Role { get; set; }
    }
}
