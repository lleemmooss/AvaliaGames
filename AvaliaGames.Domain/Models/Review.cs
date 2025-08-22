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
using Newtonsoft.Json;

namespace AvaliaGames.Domain.Models
{
    public class Review
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }
        [JsonIgnore]
        public virtual User User { get; set; }

        [Required]
        public int GameId { get; set; }
        [JsonIgnore]
        public virtual Game Game { get; set; }

        [MaxLength(500)]
        public string Comment { get; set; }

        [Range(0, 10)]
        public int Score { get; set; }

        // Navegação
        
        
        
        

        public Review()
        { }

        public Review(int user, int game, string comment, int score)
        {
            ValidadeDomain(user, game, comment, score);
        }

        public Review(int id, int user, int game, string comment, int score)
        {
            DomainValidation.When(id == 0, "O campo id é obrigatório");
            Id = id;
            ValidadeDomain(user, game, comment, score);
        }

        public void Update(int id, int user, int game, string comment, int score)
        {
            ValidadeDomain(user, game, comment, score);
        }


        private void ValidadeDomain(int user, int game, string comment, int score)
        {
            DomainValidation.When(user == 0, "O campo User não pode estar vazio");
            DomainValidation.When(game == 0, "O campo Game não pode estar vazio");
            DomainValidation.When(string.IsNullOrEmpty(comment), "O campo Comentário não pode estar vazio");
            DomainValidation.When((score >= 0 && score <=5), "Por favor, digite um valor entre 0 e 5");
            UserId = user;
            GameId = game;
            Comment = comment;
            Score = score;
        }


    }
}
