using System;
using System.Collections.Generic;

interface IItem
{
    double GetPrice();
    void Print(string indent);
}

class Product : IItem
{
    public string Name { get; }
    private readonly double _price;

    public Product(string name, double price)
    {
        Name = name;
        _price = price;
    }

    public double GetPrice() => _price;

    public void Print(string indent)
    {
        Console.WriteLine($"{indent}- {Name}: {_price}");
    }
}

class Box : IItem
{
    public string Name { get; }
    private readonly double _packagingPrice;
    private readonly List<IItem> _items = new List<IItem>();

    public Box(string name, double packagingPrice = 0)
    {
        Name = name;
        _packagingPrice = packagingPrice;
    }

    public void Add(IItem item) => _items.Add(item);

    public double GetPrice()
    {
        double sum = _packagingPrice;
        foreach (var item in _items)
            sum += item.GetPrice();
        return sum;
    }

    public void Print(string indent)
    {
        Console.WriteLine($"{indent}{Name}. упаковка: {_packagingPrice}, всего с содержимым: {GetPrice()}");
        foreach (var item in _items)
            item.Print(indent + "    ");
    }
}

class Order
{
    private readonly List<IItem> _items = new List<IItem>();

    public void Add(IItem item) => _items.Add(item);

    public double GetTotal()
    {
        double total = 0;
        foreach (var item in _items)
            total += item.GetPrice();
        return total;
    }

    public void Print()
    {
        Console.WriteLine("Состав заказа:");
        foreach (var item in _items)
            item.Print("  ");
        Console.WriteLine();
        Console.WriteLine($"Цена всего заказа: {GetTotal()}");
    }
}

class OrderGenerator
{
    private static readonly string[] Names =
    {
        "Телефон Айфон 18 про", "Велосипедик", "Зарядка лайтнинг", "Кабель(собака)","Glock19", "Мышь(компьютерная)", "Клавиатура(без нумпада)", "Лампочка", "Стол"
    };

    private readonly Random _rnd = new Random();
    private int _boxCounter = 0;

    private Product RandomProduct()
    {
        string name = Names[_rnd.Next(Names.Length)];
        double price = _rnd.Next(5, 501);
        return new Product(name, price);
    }

    private Box RandomBox(int depth)
    {
        _boxCounter++;
        var box = new Box($"Коробка #{_boxCounter}", _rnd.Next(1, 11));

        int productsCount = _rnd.Next(1, 4);
        for (int i = 0; i < productsCount; i++)
            box.Add(RandomProduct());

        if (depth < 3)
        {
            int innerBoxes = _rnd.Next(0, 3);
            for (int i = 0; i < innerBoxes; i++)
                box.Add(RandomBox(depth + 1));
        }

        return box;
    }

    public Order Generate()
    {
        _boxCounter = 0;
        var order = new Order();
        int count = _rnd.Next(2, 6);
        for (int i = 0; i < count; i++)
        {
            if (_rnd.Next(2) == 0)
                order.Add(RandomProduct());
            else
                order.Add(RandomBox(1));
        }
        return order;
    }
}

class Program
{
    static void Main()
    {
        var generator = new OrderGenerator();

        while (true)
        {
            Console.Clear();
            Order order = generator.Generate();
            order.Print();
            Console.WriteLine();
            Console.WriteLine("Для нового заказа - Enter");
            string input = Console.ReadLine();
            if (input != null && input.Trim().ToLower() == "p")
                break;
        }
    }
}