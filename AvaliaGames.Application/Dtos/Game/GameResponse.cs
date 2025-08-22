using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AvaliaGames.Domain.Models;


namespace AvaliaGames.Application.Dtos.Game
{
    public class GameResponse
    {
        public int Id { get; set; }
        public int PublisherId { get; set; }

        public AvaliaGames.Domain.Models.Publisher Publisher { get; set; }

        public string Title { get; set; }

        public string Genre { get; set; }

        public string Description { get; set; }

        public DateTime DateRelease { get; set; }

        public string Photo { get; set; }
    }
}
