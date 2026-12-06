using System;
using System.Diagnostics;

public class Program
{
    public static void Main()
    {
        var server = GameServer.Load("players.csv");

        while (true)
        {
            Console.WriteLine("1 - Подключить игрока");
            Console.WriteLine("2 - Отключить игрока");
            Console.WriteLine("3 - Показать всех игроков");
            Console.WriteLine("4 - Найти игрока");
            Console.WriteLine("5 - Изменить характеристики");
            Console.WriteLine("6 - Сравнить скорость поиска");
            Console.WriteLine("0 - Выход");

            var choice = Console.ReadLine();
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        ConnectPlayer(server);
                        break;

                    case "2":
                        server.FindByLogin(ReadText("Логин: ")).Disconnect();
                        Console.WriteLine("Игрок отключён");
                        break;

                    case "3":
                        server.PrintAll();
                        break;

                    case "4":
                        Console.WriteLine(server.FindByLogin(ReadText("Логин: ")).GetInfo());
                        break;

                    case "5":
                        ChangePlayer(server);
                        break;

                    case "6":
                        CompareSearch(server, ReadText("Логин: "));
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Нет такой команды");
                        break;
                }
            }
            catch (ArgumentException exception)
            {
                Console.WriteLine($"Ошибка: {exception.Message}");
            }
            catch (InvalidOperationException exception)
            {
                Console.WriteLine($"Ошибка: {exception.Message}");
            }

            Console.WriteLine();
        }
    }

    private static void ConnectPlayer(GameServer server)
    {
        var login = ReadText("Логин: ");

        if (server.Contains(login))
        {
            server.FindByLogin(login).Connect();
        }
        else
        {
            server.AddPlayer(new Player(login, 1, 100, true));
        }

        Console.WriteLine("Игрок подключён");
    }

    private static void ChangePlayer(GameServer server)
    {
        var player = server.FindByLogin(ReadText("Логин: "));

        player.SetLevel(int.Parse(ReadText("Новый уровень: ")));
        player.SetHealth(int.Parse(ReadText("Новое здоровье: ")));

        Console.WriteLine(player.GetInfo());
    }

    private static void CompareSearch(GameServer server, string login)
    {
        const int repeats = 10000;

        var stopwatch = Stopwatch.StartNew();
        for (var i = 0; i < repeats; i++)
        {
            server.FindByLoginInList(login);
        }
        stopwatch.Stop();
        Console.WriteLine($"Список: {stopwatch.Elapsed.TotalMilliseconds} мс");

        stopwatch = Stopwatch.StartNew();
        for (var i = 0; i < repeats; i++)
        {
            server.FindByLogin(login);
        }
        stopwatch.Stop();
        Console.WriteLine($"Словарь: {stopwatch.Elapsed.TotalMilliseconds} мс");
    }

    private static string ReadText(string message)
    {
        Console.Write(message);
        return Console.ReadLine();
    }
}