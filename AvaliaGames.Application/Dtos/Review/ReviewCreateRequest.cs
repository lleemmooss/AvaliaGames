using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaliaGames.Application.Dtos.Review
{
    public class ReviewCreateRequest
    {
        
        public int UserId { get; set; }
              
        public int GameId { get; set; }
        public string Comment { get; set; }
        public int Score { get; set; }
    }
}
