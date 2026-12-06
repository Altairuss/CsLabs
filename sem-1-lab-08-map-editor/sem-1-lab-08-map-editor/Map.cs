using System;
using System.IO;

public class Map
{
    public int Width;
    public int Height;
    public Cell[,] Cells;
    public Player Player;

    public Map(int width, int height)
    {
        Width = width;
        Height = height;
        Cells = new Cell[width, height];

        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                Cells[x, y] = new Cell('.');
            }
        }
    }

    public static Map Load(string path)
    {
        var lines = File.ReadAllLines(path);
        var size = lines[0].Split('|');
        var map = new Map(int.Parse(size[0]), int.Parse(size[1]));

        for (var y = 0; y < map.Height; y++)
        {
            for (var x = 0; x < map.Width; x++)
            {
                var symbol = lines[y + 1][x];

                if (symbol == 'P')
                {
                    map.Player.Position = new Position(x, y);
                    symbol = '.';
                }

                map.Cells[x, y] = new Cell(symbol);
            }
        }

        return map;
    }

    public void SetCell(Position position, char type)
    {
        Cells[position.X, position.Y] = new Cell(type);
    }

    public void MovePlayer(Position position)
    {
        Player.Position = position;
    }

    public MapSnapshot CreateSnapshot()
    {
        return new MapSnapshot((Cell[,])Cells.Clone(), Player.Position);
    }

    public void Restore(MapSnapshot snapshot)
    {
        Cells = (Cell[,])snapshot.Cells.Clone();
        Player.Position = snapshot.PlayerPosition;
    }

    public void Print()
    {
        for (var y = 0; y < Height; y++)
        {
            var row = "";

            for (var x = 0; x < Width; x++)
            {
                if (Player.Position.X == x && Player.Position.Y == y)
                {
                    row += 'P';
                }
                else
                {
                    row += Cells[x, y].Type;
                }
            }

            Console.WriteLine(row);
        }
    }
}