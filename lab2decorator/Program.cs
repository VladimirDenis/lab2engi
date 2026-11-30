using System;

class Order
{
    public int Id { get; }
    public double Weight { get; }

    public Order(int id, double weight)
    {
        Id = id;
        Weight = weight;
    }
}

class CourierApiStub
{
    private static readonly string[] Statuses =
    {
        "заказ принят курьерской службой",
        "заказ передан курьеру",
        "заказ в пути",
        "заказ прибыл в город назначения"
    };

    private readonly Random _rnd = new Random();

    public decimal CalculateExpressFee(double weight)
    {
        return 200 + (decimal)weight * 30;
    }

    public string GetStatus(int orderId)
    {
        return Statuses[_rnd.Next(Statuses.Length)];
    }
}

abstract class DeliverySystem
{
    public abstract string GetDescription();
    public abstract decimal CalculateCost(Order order);
    public abstract int GetDays();
    public abstract string TrackStatus(Order order);
}


class CourierDelivery : DeliverySystem
{
    public override string GetDescription() => "Курьерская доставка";
    public override decimal CalculateCost(Order order) => 300 + (decimal)order.Weight * 20;
    public override int GetDays() => 3;
    public override string TrackStatus(Order order) => "курьер везёт заказ по адресу";
}

class PostDelivery : DeliverySystem
{
    public override string GetDescription() => "Почтовая доставка";
    public override decimal CalculateCost(Order order) => 150 + (decimal)order.Weight * 10;
    public override int GetDays() => 7;
    public override string TrackStatus(Order order) => "посылка в почтовом отделении";
}

class PickupDelivery : DeliverySystem
{
    public override string GetDescription() => "Самовывоз";
    public override decimal CalculateCost(Order order) => 0;
    public override int GetDays() => 1;
    public override string TrackStatus(Order order) => "заказ готов к выдаче в пункте самовывоза";
}

abstract class DeliveryDecorator : DeliverySystem
{
    protected readonly DeliverySystem Inner;

    protected DeliveryDecorator(DeliverySystem inner)
    {
        Inner = inner;
    }

    public override string GetDescription() => Inner.GetDescription();
    public override decimal CalculateCost(Order order) => Inner.CalculateCost(order);
    public override int GetDays() => Inner.GetDays();
    public override string TrackStatus(Order order) => Inner.TrackStatus(order);
}

class ExpressDeliverySystem : DeliveryDecorator
{
    private readonly CourierApiStub _api = new CourierApiStub();

    public ExpressDeliverySystem(DeliverySystem inner) : base(inner) { }

    public override string GetDescription() => Inner.GetDescription() + " + экспресс";

    public override decimal CalculateCost(Order order)
    {
        return Inner.CalculateCost(order) + _api.CalculateExpressFee(order.Weight);
    }

    public override int GetDays() => Math.Min(Inner.GetDays(), 2);

    public override string TrackStatus(Order order) => _api.GetStatus(order.Id);
}

class Program
{
    static void Main()
    {
        var rnd = new Random();
        int orderId = 100;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Доставка:");
            Console.WriteLine();

            int count = rnd.Next(3, 6);
            for (int i = 0; i < count; i++)
            {
                orderId++;
                var order = new Order(orderId, Math.Round(rnd.NextDouble() * 9 + 1, 1));

                DeliverySystem delivery;
                switch (rnd.Next(3))
                {
                    case 0: delivery = new CourierDelivery(); break;
                    case 1: delivery = new PostDelivery(); break;
                    default: delivery = new PickupDelivery(); break;
                }

                if (rnd.Next(2) == 0)
                    delivery = new ExpressDeliverySystem(delivery);

                Console.WriteLine($"Заказ #{order.Id} (вес {order.Weight} кг)");
                Console.WriteLine($"Способ:{delivery.GetDescription()}");
                Console.WriteLine($"Стоимость:{delivery.CalculateCost(order)}");
                Console.WriteLine($"Срок:{delivery.GetDays()} дн.");
                Console.WriteLine($"Статус:{delivery.TrackStatus(order)}");
                Console.WriteLine();
            }

            Console.WriteLine("Enter - новые заказы");
            string input = Console.ReadLine();
            if (input != null && input.Trim().ToLower() == "q")
                break;
        }
    }
}