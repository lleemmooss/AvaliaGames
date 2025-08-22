using AvaliaGames.Domain.Enums;
using AvaliaGames.Domain.Validation;
using AvaliaGames.UtilLibrary;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
namespace AvaliaGames.Domain.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Username { get; set; }

        [Required, MaxLength(200)]
        public string Password { get; set; } // ideal: hash, não senha pura

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, MaxLength(100)]
        public string Email { get; set; }

        /// <summary>
        /// 1 - Admin | 2 - CommonUser
        /// </summary>
        [Required]
        public UserRole Role { get; set; }

        [JsonIgnore]
        // Navegação
        public virtual ICollection<Review> Reviews { get; set; }

        public User()
        { }

        public User(string username, string password, string name, string email, UserRole role)
        {
            ValidadeDomain(username, password, name, email, role);
        }

        public User(int id, string username, string password, string name, string email, UserRole role)
        {
            DomainValidation.When(id == 0, "O campo id é obrigatório");
            Id = id;
            ValidadeDomain(username, password, name, email, role);
        }

        public void Update(string username, string password, string name, string email, UserRole role)
        {
            ValidadeDomain(username, password, name, email, role);
        }


        private void ValidadeDomain(string username, string password, string name, string email, UserRole role)
        {
            DomainValidation.When(!Regex.IsMatch(username, @"^[A-Za-z][A-Za-z0-9_]*$"),
                                        "O campo Nome deve começar com uma letra e não pode conter espaços");
            DomainValidation.When(string.IsNullOrEmpty(password), "O campo Password não pode estar vazio");
            DomainValidation.When(string.IsNullOrEmpty(name), "O campo Name não pode estar vazio");
            DomainValidation.When(string.IsNullOrEmpty(email), "O campo Email não pode estar vazio");
            DomainValidation.When(UtilLibrary.UtilLibrary.IsValidEmail(email), "Por favor, digite um e-mail válido");
            DomainValidation.When(role == 0, "Defina um role válido para o usuário");

            Username = username;
            Password = password;
            Name = name;
            Email = email;
            Role = role;

        }
    }

   
}

