using System;
using System.Data.Entity;
using AvaliaGames.Domain.Models;
using AvaliaGames.Domain.Enums;
using AvaliaGames.Infrastructure.Migrations;


namespace AvaliaGames.Infrastructure
{
    public class BlogDbContext : DbContext
    {
        public BlogDbContext() : base("name=BlogDbConnection")
        {
            Database.SetInitializer(
                  new MigrateDatabaseToLatestVersion<BlogDbContext, Configuration>()
              );
        }

        // DbSets
        public DbSet<User> Users { get; set; }
        public DbSet<Publisher> Publishers { get; set; }
        public DbSet<Game> Games { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // User
            modelBuilder.Entity<User>()
                .HasKey(u => u.Id);

            modelBuilder.Entity<User>()
                .Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            modelBuilder.Entity<User>()
                .Property(u => u.Password)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<User>()
                .Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(100);

            // Enum UserRole armazenado como int
            modelBuilder.Entity<User>()
                .Property(u => u.Role)
                .IsRequired();

            // Publisher
            modelBuilder.Entity<Publisher>()
                .HasKey(p => p.Id);

            modelBuilder.Entity<Publisher>()
                .Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Publisher>()
                .Property(p => p.Url)
                .HasMaxLength(200);

            // Game
            modelBuilder.Entity<Game>()
                .HasKey(g => g.Id);

            modelBuilder.Entity<Game>()
                .HasRequired(g => g.Publisher)
                .WithMany(p => p.Games)
                .HasForeignKey(g => g.PublisherId)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Game>()
                .Ignore(g => g.AverageScore); // não persistido no banco

            // Review
            modelBuilder.Entity<Review>()
                .HasKey(r => r.Id);

            modelBuilder.Entity<Review>()
                .HasRequired(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId);

            modelBuilder.Entity<Review>()
                .HasRequired(r => r.Game)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.GameId);

            base.OnModelCreating(modelBuilder);
        }
    }
}
