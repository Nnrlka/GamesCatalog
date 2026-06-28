using System;
using System.Collections.Generic;
using System.Linq;
using GamesCatalog.Data;
using GamesCatalog.Models;

namespace GamesCatalog.Services
{
    public class GameService : IGameService
    {
        private readonly Microsoft.EntityFrameworkCore.DbContextOptions<GamesDbContext> _options;
        private GamesDbContext _context;

        public bool IsConnected => _context != null;

        public GameService(Microsoft.EntityFrameworkCore.DbContextOptions<GamesDbContext> options)
        {
            _options = options;
        }

        public bool Connect()
        {
            try
            {
                _context = new GamesDbContext(_options);
                _context.Database.EnsureCreated();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void Disconnect()
        {
            _context?.Dispose();
            _context = null;
        }

        private void EnsureConnected()
        {
            if (!IsConnected)
                throw new InvalidOperationException("Сначала подключитесь к базе данных.");
        }

        public IEnumerable<Game> GetAll()
        {
            EnsureConnected();
            return _context.Games.ToList();
        }

        public Game FindByTitle(string title)
        {
            EnsureConnected();
            return _context.Games.FirstOrDefault(x => x.Title.ToLower() == title.ToLower());
        }

        public IEnumerable<Game> FindByStudio(string studio)
        {
            EnsureConnected();
            return _context.Games.Where(x => x.Studio.ToLower() == studio.ToLower()).ToList();
        }

        public IEnumerable<Game> FindByTitleAndStudio(string title, string studio)
        {
            EnsureConnected();
            return _context.Games.Where(x =>
                x.Title.ToLower() == title.ToLower() &&
                x.Studio.ToLower() == studio.ToLower()).ToList();
        }

        public IEnumerable<Game> FindByStyle(string style)
        {
            EnsureConnected();
            return _context.Games.Where(x => x.Style.ToLower() == style.ToLower()).ToList();
        }

        public IEnumerable<Game> FindByReleaseYear(int year)
        {
            EnsureConnected();
            return _context.Games.Where(x => x.ReleaseYear == year).ToList();
        }

        public IEnumerable<Game> GetSinglePlayerGames()
        {
            EnsureConnected();
            return _context.Games.Where(x => x.IsSinglePlayer).ToList();
        }

        public IEnumerable<Game> GetMultiPlayerGames()
        {
            EnsureConnected();
            return _context.Games.Where(x => !x.IsSinglePlayer).ToList();
        }

        public Game GetMaxSoldGame()
        {
            EnsureConnected();
            return _context.Games.OrderByDescending(x => x.CopiesSold).FirstOrDefault();
        }

        public Game GetMinSoldGame()
        {
            EnsureConnected();
            return _context.Games.OrderBy(x => x.CopiesSold).FirstOrDefault();
        }

        public IEnumerable<Game> GetTop3BestSold()
        {
            EnsureConnected();
            return _context.Games.OrderByDescending(x => x.CopiesSold).Take(3).ToList();
        }

        public IEnumerable<Game> GetTop3WorstSold()
        {
            EnsureConnected();
            return _context.Games.OrderBy(x => x.CopiesSold).Take(3).ToList();
        }

        public bool AddGame(Game game)
        {
            EnsureConnected();

            bool exists = _context.Games.Any(x =>
                x.Title.ToLower() == game.Title.ToLower() &&
                x.Studio.ToLower() == game.Studio.ToLower());

            if (exists)
                return false;

            _context.Games.Add(game);
            _context.SaveChanges();
            return true;
        }

        public bool UpdateGame(string title, string studio, Game updatedGame)
        {
            EnsureConnected();

            var game = _context.Games.FirstOrDefault(x =>
                x.Title.ToLower() == title.ToLower() &&
                x.Studio.ToLower() == studio.ToLower());

            if (game == null)
                return false;

            game.Title = updatedGame.Title;
            game.Studio = updatedGame.Studio;
            game.Style = updatedGame.Style;
            game.ReleaseYear = updatedGame.ReleaseYear;
            game.IsSinglePlayer = updatedGame.IsSinglePlayer;
            game.CopiesSold = updatedGame.CopiesSold;

            _context.SaveChanges();
            return true;
        }

        public bool DeleteGame(string title, string studio)
        {
            EnsureConnected();

            var game = _context.Games.FirstOrDefault(x =>
                x.Title.ToLower() == title.ToLower() &&
                x.Studio.ToLower() == studio.ToLower());

            if (game == null)
                return false;

            _context.Games.Remove(game);
            _context.SaveChanges();
            return true;
        }
    }
}