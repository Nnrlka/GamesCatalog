using GamesCatalog.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Runtime.Remoting.Contexts;

namespace GamesCatalog.Data
{
    public class GamesDbContext : DbContext
    {
        public DbSet<Game> Games { get; set; }

        public GamesDbContext(DbContextOptions<GamesDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Game>().HasData(
                new Game { Id = 1, Title = "The Witcher 3", Studio = "CD Projekt", Style = "RPG", ReleaseYear = 2015, IsSinglePlayer = true, CopiesSold = 50000 },
                new Game { Id = 2, Title = "Cyberpunk 2077", Studio = "CD Projekt", Style = "RPG", ReleaseYear = 2020, IsSinglePlayer = true, CopiesSold = 25000 },
                new Game { Id = 3, Title = "CS2", Studio = "Valve", Style = "Shooter", ReleaseYear = 2023, IsSinglePlayer = false, CopiesSold = 100000 },
                new Game { Id = 4, Title = "Minecraft", Studio = "Mojang", Style = "Sandbox", ReleaseYear = 2011, IsSinglePlayer = true, CopiesSold = 300000 },
                new Game { Id = 5, Title = "Dota 2", Studio = "Valve", Style = "MOBA", ReleaseYear = 2013, IsSinglePlayer = false, CopiesSold = 200000 },
                new Game { Id = 6, Title = "Stardew Valley", Studio = "ConcernedApe", Style = "Sim", ReleaseYear = 2016, IsSinglePlayer = true, CopiesSold = 40000 }
            );
        }
    }
}