using System;
using System.Collections.Generic;
using System.IO;

public class GameServer
{
    private readonly List<Player> _players = new List<Player>();
    private readonly Dictionary<string, Player> _playersByLogin = new Dictionary<string, Player>();

    public static GameServer Load(string path)
    {
        var server = new GameServer();

        foreach (var line in File.ReadAllLines(path))
        {
            var parts = line.Split('|');
            server.AddPlayer(new Player(parts[0], int.Parse(parts[1]), int.Parse(parts[2]), bool.Parse(parts[3])));
        }

        return server;
    }

    public void AddPlayer(Player player)
    {
        if (_playersByLogin.ContainsKey(player.Login))
        {
            throw new InvalidOperationException("Игрок с таким логином уже существует");
        }

        _players.Add(player);
        _playersByLogin[player.Login] = player;
    }

    public bool Contains(string login)
    {
        return _playersByLogin.ContainsKey(login);
    }

    public Player FindByLogin(string login)
    {
        if (!_playersByLogin.TryGetValue(login, out var player))
        {
            throw new InvalidOperationException("Игрок не найден");
        }

        return player;
    }

    public Player FindByLoginInList(string login)
    {
        foreach (var player in _players)
        {
            if (player.Login == login)
            {
                return player;
            }
        }

        throw new InvalidOperationException("Игрок не найден");
    }

    public void PrintAll()
    {
        foreach (var player in _players)
        {
            Console.WriteLine(player.GetInfo());
        }
    }
}