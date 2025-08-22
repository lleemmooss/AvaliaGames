using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AvaliaGames.Domain.Validation;
using System.Security.Policy;
using System.Xml.Linq;
using System.Runtime.Remoting.Lifetime;
using Newtonsoft.Json;

namespace AvaliaGames.Domain.Models
{
    public class Game
    {
        [Key]
        public int Id { get; set; }


        [Required]
        public int PublisherId { get; set; }
        // Navegação
        [JsonIgnore]
        public virtual Publisher Publisher { get; set; }

        [Required, MaxLength(150)]
        public string Title { get; set; }

        [Required, MaxLength(50)]
        public string Genre { get; set; }

        [Required, MaxLength(200)]
        public string Description { get; set; }

        public DateTime DateRelease { get; set; }

        [Required, MaxLength(150)]
        public string Photo { get; set; }

        // Campo não mapeado no banco
        [NotMapped]
        public double AverageScore
        {
            get
            {
                if (Reviews != null && Reviews.Count > 0)
                    return Math.Round((double)Reviews.Average(r => r.Score), 2);
                return 0.0;
            }
        }

        [JsonIgnore]
        public virtual ICollection<Review> Reviews { get; set; }

        public Game()
        { }

        public Game(int publisher, string title, string genre, string description, DateTime release, string photo)
        {
            ValidadeDomain(publisher, title, genre, description, release, photo);
        }

        public Game(int id, int publisher, string title, string genre, string description, DateTime release, string photo)
        {
            DomainValidation.When(id == 0, "O campo id é obrigatório");
            Id = id;
            ValidadeDomain(publisher, title, genre, description, release, photo);
        }

        public void Update(int publisher, string title, string genre, string description, DateTime release, string photo)
        {
            ValidadeDomain(publisher, title, genre, description, release, photo);
        }


        private void ValidadeDomain(int publisher, string title, string genre, string description, DateTime release, string photo)
        {
            DomainValidation.When(publisher == 0, "O campo Publisher não pode estar vazio");
            DomainValidation.When(string.IsNullOrEmpty(title), "O campo Título não pode estar vazio");
            DomainValidation.When(string.IsNullOrEmpty(genre), "O campo Gênero não pode estar vazio");
            DomainValidation.When(string.IsNullOrEmpty(description), "O campo Descrição não pode estar vazio");
            

            PublisherId = publisher;
            Title = title;
            Genre = genre;
            Description = description;
            DateRelease = release;
            Photo = photo;
        }
    }
}
