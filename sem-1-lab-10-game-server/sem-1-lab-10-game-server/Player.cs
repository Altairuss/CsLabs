using System;

public class Player
{
    public readonly string Login;

    public int Level { get; private set; }
    public int Health { get; private set; }
    public bool IsOnline { get; private set; }

    public Player(string login, int level, int health, bool isOnline)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ArgumentException("Логин не может быть пустым");
        }

        Login = login;
        SetLevel(level);
        SetHealth(health);
        IsOnline = isOnline;
    }

    public void Connect()
    {
        IsOnline = true;
    }

    public void Disconnect()
    {
        IsOnline = false;
    }

    public void SetLevel(int level)
    {
        if (level < 1)
        {
            throw new ArgumentException("Уровень должен быть не меньше 1");
        }

        Level = level;
    }

    public void SetHealth(int health)
    {
        if (health < 0)
        {
            throw new ArgumentException("Здоровье не может быть отрицательным");
        }

        Health = health;
    }

    public string GetInfo()
    {
        var status = "offline";
        if (IsOnline)
        {
            status = "online";
        }

        return $"{Login} | уровень {Level} | здоровье {Health} | {status}";
    }
}