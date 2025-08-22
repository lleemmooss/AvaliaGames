using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaliaGames.Application.Dtos.Game
{
    public class GameCreateRequest
    {
        public int PublisherId { get; set; }
        
        public string Title { get; set; }

        public string Genre { get; set; }

        public string Description { get; set; }

        public DateTime DateRelease { get; set; }

        public string Photo { get; set; }
    }
}
