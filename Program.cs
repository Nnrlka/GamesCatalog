using Microsoft.EntityFrameworkCore;
using GamesCatalog.Data;
using GamesCatalog.Services;
using GamesCatalog.UI;

namespace GamesCatalog
{
    class Program
    {
        static void Main(string[] args)
        {
            var options = new DbContextOptionsBuilder<GamesDbContext>()
                .UseInMemoryDatabase("GamesCatalogDb")
                .Options;

            IGameService service = new GameService(options);
            ConsoleMenu.Run(service);
        }
    }
}