using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaliaGames.Application.Dtos.Publisher
{
    public class PublisherCreateRequest
    {
        
        public string Name { get; set; }

        public string Country { get; set; }

        public string Url { get; set; }
    }
}
