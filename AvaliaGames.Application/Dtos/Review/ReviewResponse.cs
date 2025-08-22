using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaliaGames.Application.Dtos.Review
{
    public class ReviewResponse
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public AvaliaGames.Domain.Models.User User { get; set; }

        public int GameId { get; set; }
        public AvaliaGames.Domain.Models.Game Game { get; set; }
        public string Comment { get; set; }
        public int Score { get; set; }
    }
}
