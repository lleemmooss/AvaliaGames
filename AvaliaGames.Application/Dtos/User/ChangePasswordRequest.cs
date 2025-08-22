using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaliaGames.Application.Dtos.User
{
    public class ChangePasswordRequest
    {
        
        public string Username { get; set; }
        public string Password { get; set; }
        public string newPassword { get; set; }
    }
}
