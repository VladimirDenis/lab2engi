using System;
using System.Collections.Generic;

interface IRoad
{
    string Name { get; }
    int Length { get; } 
    int Difficulty { get; }
}

class Road : IRoad
{
    public string Name { get; }
    public int Length { get; }
    public int Difficulty { get; }

    public Road(string name, int length, int difficulty)
    {
        Name = name;
        Length = length;
        Difficulty = difficulty;
    }
}

abstract class Transport
{
    public abstract void Drive(IRoad road);
}

class Car : Transport
{
    public string Model { get; }
    public int Speed { get; } = 90; 

    public Car(string model)
    {
        Model = model;
    }

    public override void Drive(IRoad road)
    {
        double speed = (double)Speed / road.Difficulty;
        double time = road.Length / speed;
        Console.WriteLine($"Машина {Model} едет по дороге \"{road.Name}\" ({road.Length} км). Время в пути: {time:F1} ч");
    }
}

class Donkey
{
    public string Name { get; }
    public int Speed { get; } = 8; 
    public int Energy { get; set; } = 100;

    public Donkey(string name)
    {
        Name = name;
    }
    public void Eat()
    {
        Energy = Math.Min(100, Energy + 40);
        Console.WriteLine($"Осёл {Name} кушать. Энергия: {Energy}");
    }
}

class Saddle : Transport
{
    private readonly Donkey _donkey;

    public Saddle(Donkey donkey)
    {
        _donkey = donkey;
    }

    public override void Drive(IRoad road)
    {
        Console.WriteLine($"Едем на осле {_donkey.Name} по дороге \"{road.Name}\" ({road.Length} км)");

        double time = 0;
        for (int km = 1; km <= road.Length; km++)
        {
            int cost = road.Difficulty;
            if (_donkey.Energy < cost)
            {
                _donkey.Eat();
                time += 0.5;
            }
            _donkey.Energy -= cost;
            time += 1.0 / _donkey.Speed;
        }

        Console.WriteLine($"Приехали. Время в пути: {time:F1} ч, осталось энергии: {_donkey.Energy}");
    }
}

class Program
{
    static void Main()
    {
        var rnd = new Random();
        string[] roadNames = { "Шоссе", "Просёлочная", "Горная тропа", "Лесная дорога", "Деревенская" };
        string[] donkNames = { "Ишак", "Максим", "Эээ ну ээ осел", "Шрек"};
        var transports = new List<Transport>
        {
            new Car("Lada"),
            new Saddle(new Donkey(donkNames[rnd.Next(donkNames.Length)]))
        };

        while (true)
        {
            Console.Clear();

            IRoad road = new Road(
                roadNames[rnd.Next(roadNames.Length)],
                rnd.Next(5, 51),
                rnd.Next(1, 4));

            Console.WriteLine($"Дорога: {road.Name}, длина {road.Length} км, сложность {road.Difficulty}");
            Console.WriteLine();

            foreach (Transport t in transports)
                t.Drive(road);

            Console.WriteLine();
            Console.WriteLine("Enter - случайная дорога");
            string input = Console.ReadLine();
            if (input != null && input.Trim().ToLower() == "q")
                break;
        }
    }
}