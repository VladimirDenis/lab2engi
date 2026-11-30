using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading;


public interface IDataService
{
    string GetData(int id);
    int Sum(int a, int b);
}

public class DataService : IDataService
{
    public string GetData(int id)
    {
        return $"данные записи #{id}";
    }

    public int Sum(int a, int b) => a + b;
}
public class LoggingProxy<T> : DispatchProxy where T : class
{
    private T _target;

    public static T Create(T target)
    {
        object proxy = Create<T, LoggingProxy<T>>();
        ((LoggingProxy<T>)proxy)._target = target;
        return (T)proxy;
    }

    protected override object Invoke(MethodInfo targetMethod, object[] args)
    {
        Console.WriteLine($"[прокси] вызов {targetMethod.Name}({string.Join(", ", args)})");
        var sw = Stopwatch.StartNew();

        try
        {
            object result = targetMethod.Invoke(_target, args); 
            sw.Stop();
            Console.WriteLine($"[прокси] {targetMethod.Name} выполнен за {sw.ElapsedMilliseconds} мс, результат: {result}");
            return result;
        }
        catch (TargetInvocationException ex)
        {
            Console.WriteLine($"[прокси] ошибка в {targetMethod.Name}: {ex.InnerException?.Message}");
            throw ex.InnerException ?? ex;
        }
    }
}

class Program
{
    static void Main()
    {
        var rnd = new Random();
        IDataService service = LoggingProxy<IDataService>.Create(new DataService());

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Работа с сервисом через прокси:");
            Console.WriteLine();

            for (int i = 0; i < 3; i++)
            {
                int id = rnd.Next(1, 100);
                Console.WriteLine($"Запрос: GetData({id})");
                Console.WriteLine($"Клиент получил: {service.GetData(id)}");
                Console.WriteLine();
            }

            int a = rnd.Next(1, 50), b = rnd.Next(1, 50);
            Console.WriteLine($"Запрос: Sum({a}, {b})");
            Console.WriteLine($"Клиент получил: {service.Sum(a, b)}");

            Console.WriteLine();
            Console.WriteLine("Enter - повторить со случайными данными");
            string input = Console.ReadLine();
            if (input != null && input.Trim().ToLower() == "q")
                break;
        }
    }
}