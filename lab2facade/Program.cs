using System;
using System.Collections.Generic;
class Order
{
    public int UserId { get; }
    public string Product { get; }
    public decimal Price { get; }

    public Order(int userId, string product, decimal price)
    {
        UserId = userId;
        Product = product;
        Price = price;
    }
}

class UsersDbContext
{
    private readonly Dictionary<int, string> _users = new Dictionary<int, string>();
    private int _nextId = 1;

    public int AddUser(string name)
    {
        int id = _nextId++;
        _users[id] = name;
        Console.WriteLine($"UsersDB] добавлен пользователь #{id}: {name}");
        return id;
    }

    public bool UserExists(int id)
    {
        Console.WriteLine($"[UsersDB] проверка пользователя #{id}");
        return _users.ContainsKey(id);
    }

    public string GetUserName(int id)
    {
        Console.WriteLine($"[UsersDB] чтение имени пользователя #{id}");
        return _users[id];
    }
}

// Контекст 2: доступ к базе заказов (имитация другой БД в памяти)
class OrdersDbContext
{
    private readonly List<Order> _orders = new List<Order>();

    public void AddOrder(Order order)
    {
        _orders.Add(order);
        Console.WriteLine($"[OrdersDB] добавлен заказ: {order.Product}, {order.Price} (пользователь #{order.UserId})");
    }

    public List<Order> GetOrders(int userId)
    {
        Console.WriteLine($"[OrdersDB] чтение заказов пользователя #{userId}");
        return _orders.FindAll(o => o.UserId == userId);
    }
}
class DataGateway
{
    private readonly UsersDbContext _usersDb = new UsersDbContext();
    private readonly OrdersDbContext _ordersDb = new OrdersDbContext();

    public int RegisterUser(string name)
    {
        return _usersDb.AddUser(name);
    }

    public bool PlaceOrder(int userId, string product, decimal price)
    {

        if (!_usersDb.UserExists(userId))
        {
            Console.WriteLine($"Ошибка: пользователь #{userId} не найден");
            return false;
        }

        _ordersDb.AddOrder(new Order(userId, product, price));
        return true;
    }

    public void PrintUserReport(int userId)
    {

        string name = _usersDb.GetUserName(userId);
        List<Order> orders = _ordersDb.GetOrders(userId);

        decimal total = 0;
        foreach (var o in orders)
            total += o.Price;

        Console.WriteLine();
        Console.WriteLine($"Отчёт: {name} (#{userId}), заказов: {orders.Count}, на сумму: {total}");
        foreach (var o in orders)
            Console.WriteLine($"-{o.Product}: {o.Price}");
    }
}

class Program
{
    static void Main()
    {
        var rnd = new Random();
        string[] names = { "Лебедев", "Шабаршов", "Кузнецов", "Селестов", "Буянов" };
        string[] products = { "Ноутбук", "Наушники", "Монитор", "Клавиатура", "Мышь" };

        while (true)
        {
            Console.Clear();

            var gateway = new DataGateway();
            var userIds = new List<int>();

            Console.WriteLine("Регистрация пользователей:");
            int usersCount = rnd.Next(2, 4);
            for (int i = 0; i < usersCount; i++)
                userIds.Add(gateway.RegisterUser(names[rnd.Next(names.Length)]));

            Console.WriteLine();
            Console.WriteLine("Оформление заказов:");
            int ordersCount = rnd.Next(3, 7);
            for (int i = 0; i < ordersCount; i++)
            {
                int id = userIds[rnd.Next(userIds.Count)];
                gateway.PlaceOrder(id, products[rnd.Next(products.Length)], rnd.Next(500, 5001));
            }

            Console.WriteLine();
            Console.WriteLine("Попытка заказа для несуществующего пользователя:");
            gateway.PlaceOrder(999, "Мышь", 700);

            Console.WriteLine();
            Console.WriteLine("Отчёты по пользователям:");
            foreach (int id in userIds)
                gateway.PrintUserReport(id);

            Console.WriteLine();
            Console.WriteLine("Enter - новый запуск");
            string input = Console.ReadLine();
            if (input != null && input.Trim().ToLower() == "q")
                break;
        }
    }
}