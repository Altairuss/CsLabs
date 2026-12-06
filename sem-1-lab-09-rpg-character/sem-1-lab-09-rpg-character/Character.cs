using System;

public class Character
{
    public readonly string Name;
    public readonly int MaxHealth;

    public string CharacterClass{get; private set;}
    public int Health{get; private set;}
    public int Level{get; private set;}
    public int Experience{get; private set;}
    public int Gold{get; private set;}
    public int Strength{get; private set;}
    public int Defense{get; private set;}

    public Character(string name, int maxHealth)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя не может быть пустым");
        }

        if (maxHealth <= 0)
        {
            throw new ArgumentException("Максимальное здоровье должно быть больше нуля");
        }

        Name = name;
        MaxHealth = maxHealth;
        Health = maxHealth;
        Level = 1;
        CharacterClass = "";
    }

    public Character(string name, string characterClass, int maxHealth, int level, int experience, int gold,
        int strength, int defense) : this(name, maxHealth)
    {
        if (level < 1 || experience < 0 || gold < 0)
        {
            throw new ArgumentException("Уровень должен быть от 1, опыт и золото не могут быть отрицательными");
        }

        CharacterClass = characterClass;
        Level = level;
        Experience = experience;
        Gold = gold;
        Strength = strength;
        Defense = defense;
    }

    public void TakeDamage(int damage)
    {
        CheckNotNegative(damage);

        Health -= damage;
        if (Health < 0)
        {
            Health = 0;
        }
    }

    public void Heal(int amount)
    {
        CheckNotNegative(amount);

        Health += amount;
        if (Health > MaxHealth)
        {
            Health = MaxHealth;
        }
    }

    public void GainExperience(int amount)
    {
        CheckNotNegative(amount);
        Experience += amount;
    }

    public void LevelUp()
    {
        Level++;
    }

    public void GainGold(int amount)
    {
        CheckNotNegative(amount);
        Gold += amount;
    }

    public void SpendGold(int amount)
    {
        CheckNotNegative(amount);

        if (amount > Gold)
        {
            throw new InvalidOperationException("Недостаточно золота");
        }

        Gold -= amount;
    }

    public string GetInfo()
    {
        return $"Имя: {Name}\nКласс: {CharacterClass}\nУровень: {Level}\nОпыт: {Experience}\n" +
            $"Здоровье: {Health}/{MaxHealth}\nЗолото: {Gold}\nСила: {Strength}\nЗащита: {Defense}";
    }

    private static void CheckNotNegative(int value)
    {
        if (value < 0)
        {
            throw new ArgumentException("Значение не может быть отрицательным");
        }
    }
}