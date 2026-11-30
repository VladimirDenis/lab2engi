using System;
using System.IO;

interface ILogWriter
{
    string Name { get; }
    void Write(string level, string message);
}

class ConsoleLogWriter : ILogWriter
{
    public string Name => "консоль";

    public void Write(string level, string message)
    {
        Console.WriteLine($"[{level}] {message}");
    }
}

class FileLogWriter : ILogWriter
{
    private readonly string _path;

    public string Name => $"файл ({_path})";

    public FileLogWriter(string path)
    {
        _path = path;
    }

    public void Write(string level, string message)
    {
        string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {message}{Environment.NewLine}";
        File.AppendAllText(_path, line);
        Console.WriteLine($"(в файл) [{level}] {message}");
    }
}

abstract class Logger
{
    private ILogWriter _writer;

    protected Logger(ILogWriter writer)
    {
        _writer = writer;
    }

    public void SetWriter(ILogWriter writer) => _writer = writer;

    public void Info(string message) => _writer.Write("INFO", message);
    public void Warning(string message) => _writer.Write("WARN", message);
    public void Error(string message) => _writer.Write("ERROR", message);
}

class OrderLogger : Logger
{
    public OrderLogger(ILogWriter writer) : base(writer) { }

    public void OrderCreated(int orderId, string customer, decimal sum)
        => Info($"Заказ #{orderId} создан. Клиент: {customer}, сумма: {sum}");

    public void OutOfStock(int orderId, string product)
        => Warning($"Заказ #{orderId}: товара \"{product}\" нет на складе");
}

class PaymentLogger : Logger
{
    public PaymentLogger(ILogWriter writer) : base(writer) { }

    public void PaymentSuccess(int orderId, decimal sum)
        => Info($"Заказ #{orderId} оплачен, сумма: {sum}");

    public void PaymentFailed(int orderId, string reason)
        => Error($"Заказ #{orderId}: оплата не прошла. Причина: {reason}");
}

class Program
{
    static void Main()
    {
        var rnd = new Random();
        string[] customers = { "Лебедев", "Шабаршов", "Кукорекурин", "Кузнецов" };
        string[] products = { "Ноутбук", "Наушники", "Монитор", "Клавиатура", "Мышь" };
        string[] reasons = { "недостаточно средств", "карта заблокирована", "превышено время ожидания" };

        ILogWriter console = new ConsoleLogWriter();
        ILogWriter file = new FileLogWriter("shop.log");
        ILogWriter current = console;

        var orderLogger = new OrderLogger(current);
        var paymentLogger = new PaymentLogger(current);

        int orderId = 1000;

        while (true)
        {
            Console.Clear();
            Console.WriteLine($"Способ логирования: {current.Name}");
            Console.WriteLine();

            int count = rnd.Next(2, 5);
            for (int i = 0; i < count; i++)
            {
                orderId++;
                decimal sum = rnd.Next(500, 5001);

                orderLogger.OrderCreated(orderId, customers[rnd.Next(customers.Length)], sum);

                if (rnd.Next(4) == 0)
                    orderLogger.OutOfStock(orderId, products[rnd.Next(products.Length)]);

                if (rnd.Next(10) < 7)
                    paymentLogger.PaymentSuccess(orderId, sum);
                else
                    paymentLogger.PaymentFailed(orderId, reasons[rnd.Next(reasons.Length)]);
            }

            Console.WriteLine();
            Console.WriteLine("Enter - новые заказы, w - сменить способ логирования");
            string input = Console.ReadLine()?.Trim().ToLower();

            if (input == "q")
                break;

            if (input == "w")
            {
                current = current == console ? file : console;
                orderLogger.SetWriter(current);
                paymentLogger.SetWriter(current);
            }
        }
    }
}