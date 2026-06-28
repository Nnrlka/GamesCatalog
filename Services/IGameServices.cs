using System.Collections.Generic;
using GamesCatalog.Models;

namespace GamesCatalog.Services
{
    public interface IGameService
    {
        bool Connect();
        void Disconnect();
        bool IsConnected { get; }

        IEnumerable<Game> GetAll();
        Game FindByTitle(string title);
        IEnumerable<Game> FindByStudio(string studio);
        IEnumerable<Game> FindByTitleAndStudio(string title, string studio);
        IEnumerable<Game> FindByStyle(string style);
        IEnumerable<Game> FindByReleaseYear(int year);

        IEnumerable<Game> GetSinglePlayerGames();
        IEnumerable<Game> GetMultiPlayerGames();
        Game GetMaxSoldGame();
        Game GetMinSoldGame();
        IEnumerable<Game> GetTop3BestSold();
        IEnumerable<Game> GetTop3WorstSold();

        bool AddGame(Game game);
        bool UpdateGame(string title, string studio, Game updatedGame);
        bool DeleteGame(string title, string studio);
    }
}