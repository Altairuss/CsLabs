using System;

public class Program
{
    public static void Main()
    {
        var map = Map.Load("map.txt");
        MapSnapshot? snapshot = null;

        while (true)
        {
            Console.WriteLine("1 - Показать карту");
            Console.WriteLine("2 - Изменить клетку");
            Console.WriteLine("3 - Разместить или переместить игрока");
            Console.WriteLine("4 - Создать снимок карты");
            Console.WriteLine("5 - Восстановить снимок");
            Console.WriteLine("6 - Создать новую карту");
            Console.WriteLine("0 - Выход");

            var choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    map.Print();
                    break;

                case "2":
                    ChangeCell(map);
                    break;

                case "3":
                    map.MovePlayer(ReadPosition());
                    break;

                case "4":
                    snapshot = map.CreateSnapshot();
                    Console.WriteLine("Снимок создан");
                    break;

                case "5":
                    if (snapshot == null)
                    {
                        Console.WriteLine("Снимок ещё не создан");
                    }
                    else
                    {
                        map.Restore(snapshot);
                        Console.WriteLine("Снимок восстановлен");
                    }
                    break;

                case "6":
                    map = CreateMap();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Нет такой команды");
                    break;
            }

            Console.WriteLine();
        }
    }

    private static Position ReadPosition()
    {
        Console.Write("Введите координату X: ");
        var x = int.Parse(Console.ReadLine());
        Console.Write("Введите координату Y: ");
        var y = int.Parse(Console.ReadLine());

        return new Position(x, y);
    }

    private static void ChangeCell(Map map)
    {
        var position = ReadPosition();

        Console.WriteLine("Выберите новый тип клетки:");
        Console.WriteLine("1 - Земля");
        Console.WriteLine("2 - Стена");
        Console.WriteLine("3 - Вода");

        switch (Console.ReadLine())
        {
            case "1":
                map.SetCell(position, '.');
                break;

            case "2":
                map.SetCell(position, '#');
                break;

            case "3":
                map.SetCell(position, 'W');
                break;

            default:
                Console.WriteLine("Нет такого типа");
                break;
        }
    }

    private static Map CreateMap()
    {
        Console.Write("Ширина: ");
        var width = int.Parse(Console.ReadLine());
        Console.Write("Высота: ");
        var height = int.Parse(Console.ReadLine());

        return new Map(width, height);
    }
}