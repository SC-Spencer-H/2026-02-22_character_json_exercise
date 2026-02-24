using App.Classes;
using System.Text.Json;

internal class Program
{
    static void Main()
    {

        GameCharacter hero = new GameCharacter
        {
            Name = "Arin",
            ClassType = "Mage",
            Level = 5,
            Health = 80,
            Mana = 120
        };

        string path = @"Resources\character.json";
        File.WriteAllText(path, JsonSerializer.Serialize(hero));

        Console.WriteLine("Loading character...");
        GameCharacter loadedHero = JsonSerializer.Deserialize<GameCharacter>(File.ReadAllText(path));

        Console.WriteLine($"Name: {loadedHero.Name}");
        Console.WriteLine($"Class: {loadedHero.ClassType}");
        Console.WriteLine($"Level: {loadedHero.Level}");
        Console.WriteLine($"Health: {loadedHero.Health}");
        Console.WriteLine($"Mana: {loadedHero.Mana}");
    }
}