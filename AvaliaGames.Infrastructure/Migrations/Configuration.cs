namespace AvaliaGames.Infrastructure.Migrations
{
    using AvaliaGames.Domain.Models;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;
    using AvaliaGames.UtilLibrary;
    using AvaliaGames.Domain.Enums;

    internal sealed class Configuration : DbMigrationsConfiguration<AvaliaGames.Infrastructure.BlogDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
            MigrationsDirectory = @"Migrations";
        }

        protected override void Seed(AvaliaGames.Infrastructure.BlogDbContext context)
        {
            if (!context.Users.Any(u => u.Username == "Administrador"))
            {
                
                var hashed = PasswordHelper.HashPassword("SenhaForte123!");

                context.Users.Add(new User
                {
                    Username = "Administrador",
                    Name = "Admin",
                    Password = hashed,
                    Email = "admin@avaliagames.com.br",
                    Role = UserRole.Admin
                });
                context.SaveChanges();
            }
        }
    }
}
