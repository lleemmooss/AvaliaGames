using AvaliaGames.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaliaGames.Application.Dtos.User
{
    public class LoginResponse
    {
        public string Token { get; set; }
        public UserRole Role { get; set; }
        public string Username { get; set; }
        public int UserId { get; set; }
        public DateTime Expiration { get; set; }
    }
}
