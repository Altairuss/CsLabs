using System;
using System.IO;

public class Program
{
    public static void Main()
    {
        var character = LoadCharacter("character.txt");

        while (true)
        {
            Console.WriteLine("1 - Показать информацию о персонаже");
            Console.WriteLine("2 - Получить урон");
            Console.WriteLine("3 - Восстановить здоровье");
            Console.WriteLine("4 - Получить опыт");
            Console.WriteLine("5 - Получить золото");
            Console.WriteLine("6 - Потратить золото");
            Console.WriteLine("7 - Повысить уровень");
            Console.WriteLine("0 - Выход");

            var choice = Console.ReadLine();
            Console.WriteLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        Console.WriteLine(character.GetInfo());
                        break;

                    case "2":
                        character.TakeDamage(ReadNumber("Введите количество полученного урона: "));
                        break;

                    case "3":
                        character.Heal(ReadNumber("Введите количество восстанавливаемого здоровья: "));
                        break;

                    case "4":
                        character.GainExperience(ReadNumber("Введите количество опыта: "));
                        break;

                    case "5":
                        character.GainGold(ReadNumber("Введите количество полученного золота: "));
                        break;

                    case "6":
                        character.SpendGold(ReadNumber("Введите количество потраченного золота: "));
                        break;

                    case "7":
                        character.LevelUp();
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

    private static Character LoadCharacter(string path)
    {
        var parts = File.ReadAllText(path).Trim().Split('|');

        return new Character(parts[0], parts[1], int.Parse(parts[2]), int.Parse(parts[3]), int.Parse(parts[4]),
            int.Parse(parts[5]), int.Parse(parts[6]), int.Parse(parts[7]));
    }

    private static int ReadNumber(string message)
    {
        Console.Write(message);
        return int.Parse(Console.ReadLine());
    }
}