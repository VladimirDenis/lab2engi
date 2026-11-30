using System;
using System.Collections.Generic;

class TreeType
{
    public string Name { get; }
    public string Color { get; }
    public string Texture { get; } 

    public TreeType(string name, string color, string texture)
    {
        Name = name;
        Color = color;
        Texture = texture;
    }

    public string Draw(int x, int y)
    {
        return $"{Name} ({Color}, текстура \"{Texture}\") в точке ({x}, {y})";
    }
}

class TreeFactory
{
    private readonly Dictionary<string, TreeType> _cache = new Dictionary<string, TreeType>();

    public int Created { get; private set; } 
    public int Reused { get; private set; } 

    public int CacheSize => _cache.Count;

    public TreeType GetTreeType(string name, string color, string texture)
    {
        string key = $"{name}_{color}_{texture}";

        if (_cache.TryGetValue(key, out TreeType type))
        {
            Reused++;
            return type;
        }

        type = new TreeType(name, color, texture);
        _cache[key] = type;
        Created++;
        Console.WriteLine($"[кэш] создан новый тип дерева: {name}");
        return type;
    }
}

class Tree
{
    public int X { get; }
    public int Y { get; }
    public TreeType Type { get; }

    public Tree(int x, int y, TreeType type)
    {
        X = x;
        Y = y;
        Type = type;
    }

    public string Draw() => Type.Draw(X, Y);
}

class Forest
{
    private readonly List<Tree> _trees = new List<Tree>();
    private readonly TreeFactory _factory;

    public int Count => _trees.Count;

    public Forest(TreeFactory factory)
    {
        _factory = factory;
    }

    public void PlantTree(int x, int y, string name, string color, string texture)
    {
        TreeType type = _factory.GetTreeType(name, color, texture);
        _trees.Add(new Tree(x, y, type));
    }

    public void PrintFirst(int n)
    {
        for (int i = 0; i < Math.Min(n, _trees.Count); i++)
            Console.WriteLine($"   {i + 1}. {_trees[i].Draw()}");
    }
}

class Program
{
    static void Main()
    {
        var rnd = new Random();

        string[][] species =
        {
            new[] { "Дуб", "зелёный", "oak.png" },
            new[] { "Сосна", "тёмно-зелёный", "pine.png" },
            new[] { "Берёза", "светло-зелёный", "birch.png" },
            new[] { "Клён", "красный", "maple.png" },
            new[] { "Ель", "синеватый", "spruce.png" }
        };

        var factory = new TreeFactory();

        const int typeSize = 1000; 
        const int treeSize = 16; 

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Посадка леса:");

            var forest = new Forest(factory);
            int createdBefore = factory.Created;
            int reusedBefore = factory.Reused;

            int count = rnd.Next(100, 1001);
            for (int i = 0; i < count; i++)
            {
                string[] s = species[rnd.Next(species.Length)];
                forest.PlantTree(rnd.Next(0, 1000), rnd.Next(0, 1000), s[0], s[1], s[2]);
            }

            Console.WriteLine();
            Console.WriteLine("Первые 5 деревьев:");
            forest.PrintFirst(5);

            long withoutFlyweight = (long)count * (typeSize + treeSize);
            long withFlyweight = (long)factory.CacheSize * typeSize + (long)count * treeSize;

            Console.WriteLine();
            Console.WriteLine($"Посажено деревьев:           {forest.Count}");
            Console.WriteLine($"Новых типов создано сейчас:  {factory.Created - createdBefore}");
            Console.WriteLine($"Взято из кэша сейчас:        {factory.Reused - reusedBefore}");
            Console.WriteLine($"Всего типов в кэше:          {factory.CacheSize}");
            Console.WriteLine();
            Console.WriteLine($"Память без Flyweight (оценка): {withoutFlyweight} байт");
            Console.WriteLine($"Память с Flyweight (оценка):   {withFlyweight} байт");

            Console.WriteLine();
            Console.WriteLine("Enter - посадить новый лес");
            string input = Console.ReadLine();
            if (input != null && input.Trim().ToLower() == "q")
                break;
        }
    }
}