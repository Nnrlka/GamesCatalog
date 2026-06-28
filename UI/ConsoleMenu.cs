using System;
using GamesCatalog.Models;
using GamesCatalog.Services;

namespace GamesCatalog.UI
{
    public static class ConsoleMenu
    {
        public static void Run(IGameService service)
        {
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine();
                Console.WriteLine("1 - Подключиться");
                Console.WriteLine("2 - Отключиться");
                Console.WriteLine("3 - Показать все игры");
                Console.WriteLine("4 - Поиск по названию игры");
                Console.WriteLine("5 - Поиск по названию студии");
                Console.WriteLine("6 - Поиск по названию студии и игры");
                Console.WriteLine("7 - Поиск по стилю");
                Console.WriteLine("8 - Поиск по году релиза");
                Console.WriteLine("9 - Однопользовательские игры");
                Console.WriteLine("10 - Многопользовательские игры");
                Console.WriteLine("11 - Игра с максимумом продаж");
                Console.WriteLine("12 - Игра с минимумом продаж");
                Console.WriteLine("13 - Топ-3 самых продаваемых");
                Console.WriteLine("14 - Топ-3 самых непродаваемых");
                Console.WriteLine("15 - Добавить игру");
                Console.WriteLine("16 - Изменить игру");
                Console.WriteLine("17 - Удалить игру");
                Console.WriteLine("0 - Выход");
                Console.Write("Выбор: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        Console.WriteLine(service.Connect()
                            ? "Подключение успешно."
                            : "Ошибка подключения.");
                        break;

                    case "2":
                        service.Disconnect();
                        Console.WriteLine("Отключено.");
                        break;

                    case "3":
                        PrintGames(service.GetAll());
                        break;

                    case "4":
                        Console.Write("Название игры: ");
                        PrintGame(service.FindByTitle(Console.ReadLine()));
                        break;

                    case "5":
                        Console.Write("Название студии: ");
                        PrintGames(service.FindByStudio(Console.ReadLine()));
                        break;

                    case "6":
                        Console.Write("Название игры: ");
                        var title = Console.ReadLine();
                        Console.Write("Название студии: ");
                        var studio = Console.ReadLine();
                        PrintGames(service.FindByTitleAndStudio(title, studio));
                        break;

                    case "7":
                        Console.Write("Стиль: ");
                        PrintGames(service.FindByStyle(Console.ReadLine()));
                        break;

                    case "8":
                        Console.Write("Год релиза: ");
                        if (int.TryParse(Console.ReadLine(), out int year))
                            PrintGames(service.FindByReleaseYear(year));
                        break;

                    case "9":
                        PrintGames(service.GetSinglePlayerGames());
                        break;

                    case "10":
                        PrintGames(service.GetMultiPlayerGames());
                        break;

                    case "11":
                        PrintGame(service.GetMaxSoldGame());
                        break;

                    case "12":
                        PrintGame(service.GetMinSoldGame());
                        break;

                    case "13":
                        PrintGames(service.GetTop3BestSold());
                        break;

                    case "14":
                        PrintGames(service.GetTop3WorstSold());
                        break;

                    case "15":
                        AddGame(service);
                        break;

                    case "16":
                        UpdateGame(service);
                        break;

                    case "17":
                        DeleteGame(service);
                        break;

                    case "0":
                        exit = true;
                        break;

                    default:
                        Console.WriteLine("Неверный пункт меню.");
                        break;
                }
            }
        }

        static void AddGame(IGameService service)
        {
            var game = ReadGame();

            bool added = service.AddGame(game);
            Console.WriteLine(added ? "Игра добавлена." : "Такая игра уже существует.");
        }

        static void UpdateGame(IGameService service)
        {
            Console.Write("Название текущей игры: ");
            var title = Console.ReadLine();
            Console.Write("Студия текущей игры: ");
            var studio = Console.ReadLine();

            var game = ReadGame();

            bool updated = service.UpdateGame(title, studio, game);
            Console.WriteLine(updated ? "Игра изменена." : "Игра не найдена.");
        }

        static void DeleteGame(IGameService service)
        {
            Console.Write("Название игры: ");
            var title = Console.ReadLine();
            Console.Write("Студия: ");
            var studio = Console.ReadLine();

            var found = service.FindByTitleAndStudio(title, studio);
            bool exists = false;
            foreach (var g in found)
            {
                Console.WriteLine($"{g.Title} | {g.Studio} | {g.Style} | {g.ReleaseYear} | {g.IsSinglePlayer} | {g.CopiesSold}");
                exists = true;
            }

            if (!exists)
            {
                Console.WriteLine("Игра не найдена.");
                return;
            }

            Console.Write("Удалить игру? (да/нет): ");
            var answer = Console.ReadLine();

            if (answer?.ToLower() == "да")
                Console.WriteLine(service.DeleteGame(title, studio) ? "Игра удалена." : "Ошибка удаления.");
            else
                Console.WriteLine("Удаление отменено.");
        }

        static Game ReadGame()
        {
            Console.Write("Название: ");
            var title = Console.ReadLine();

            Console.Write("Студия: ");
            var studio = Console.ReadLine();

            Console.Write("Стиль: ");
            var style = Console.ReadLine();

            Console.Write("Год релиза: ");
            int.TryParse(Console.ReadLine(), out int year);

            Console.Write("Однопользовательская? (да/нет): ");
            var single = Console.ReadLine();
            bool isSingle = single?.ToLower() == "да";

            Console.Write("Продано копий: ");
            int.TryParse(Console.ReadLine(), out int sold);

            return new Game
            {
                Title = title,
                Studio = studio,
                Style = style,
                ReleaseYear = year,
                IsSinglePlayer = isSingle,
                CopiesSold = sold
            };
        }

        static void PrintGame(Game game)
        {
            if (game == null)
            {
                Console.WriteLine("Ничего не найдено.");
                return;
            }

            Console.WriteLine($"{game.Id}\t{game.Title}\t{game.Studio}\t{game.Style}\t{game.ReleaseYear}\t{game.IsSinglePlayer}\t{game.CopiesSold}");
        }

        static void PrintGames(System.Collections.Generic.IEnumerable<Game> games)
        {
            bool any = false;

            foreach (var game in games)
            {
                Console.WriteLine($"{game.Id}\t{game.Title}\t{game.Studio}\t{game.Style}\t{game.ReleaseYear}\t{game.IsSinglePlayer}\t{game.CopiesSold}");
                any = true;
            }

            if (!any)
                Console.WriteLine("Ничего не найдено.");
        }
    }
}