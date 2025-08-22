using AvaliaGames.Domain.Enums;
using AvaliaGames.Domain.Validation;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaliaGames.Domain.Models
{
    public class Publisher
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(50)]
        public string Country { get; set; }

        [MaxLength(200)]
        public string Url { get; set; }

        [JsonIgnore]
        // Navegação
        public virtual ICollection<Game> Games { get; set; }

        public Publisher()
        { }

        public Publisher(string name, string country, string url)
        {
            ValidadeDomain(name, country, url);
        }

        public Publisher(int id, string name, string country, string url)
        {
            DomainValidation.When(id == 0, "O campo id é obrigatório");
            Id = id;
            ValidadeDomain(name, country, url);
        }

        public void Update(int id, string name, string country, string url)
        {
            ValidadeDomain(name, country, url);
        }


        private void ValidadeDomain(string name, string country, string url)
        {
            DomainValidation.When(string.IsNullOrEmpty(name), "O campo Name não pode estar vazio");
            DomainValidation.When(string.IsNullOrEmpty(country), "O campo País não pode estar vazio");
            DomainValidation.When(UtilLibrary.UtilLibrary.IsValidUrl(url), "Por favor, digite uma URL válida");
            Name = name;
            Country = country;
            Url = url;
        }


    }
}
