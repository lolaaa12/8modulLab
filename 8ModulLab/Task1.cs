using System;
using System.Globalization;

namespace CafeOrderDecorator
{
    //  Интерфейс напитка
    public interface IBeverage
    {
        double GetCost();           // Получить стоимость напитка
        string GetDescription();    // Получить описание напитка
    }

    //  Базовый напиток — кофе
    public class Coffee : IBeverage
    {
        public double GetCost() => 50.0;
        public string GetDescription() => "Coffee";
    }

    // Пример другого базового напитка
    public class Tea : IBeverage
    {
        public double GetCost() => 40.0;
        public string GetDescription() => "Tea";
    }

    // Абстрактный декоратор
    public abstract class BeverageDecorator : IBeverage
    {
        protected IBeverage _beverage;

        public BeverageDecorator(IBeverage beverage)
        {
            _beverage = beverage;
        }

        public virtual double GetCost() => _beverage.GetCost();
        public virtual string GetDescription() => _beverage.GetDescription();
    }

    //  Конкретные декораторы
    public class MilkDecorator : BeverageDecorator
    {
        public MilkDecorator(IBeverage beverage) : base(beverage) { }

        public override double GetCost() => base.GetCost() + 10.0;
        public override string GetDescription() => base.GetDescription() + ", Milk";
    }

    public class SugarDecorator : BeverageDecorator
    {
        public SugarDecorator(IBeverage beverage) : base(beverage) { }

        public override double GetCost() => base.GetCost() + 5.0;
        public override string GetDescription() => base.GetDescription() + ", Sugar";
    }

    public class ChocolateDecorator : BeverageDecorator
    {
        public ChocolateDecorator(IBeverage beverage) : base(beverage) { }

        public override double GetCost() => base.GetCost() + 15.0;
        public override string GetDescription() => base.GetDescription() + ", Chocolate";
    }

    //  Новые декораторы
    public class VanillaDecorator : BeverageDecorator
    {
        public VanillaDecorator(IBeverage beverage) : base(beverage) { }

        public override double GetCost() => base.GetCost() + 12.0;
        public override string GetDescription() => base.GetDescription() + ", Vanilla";
    }

    public class CinnamonDecorator : BeverageDecorator
    {
        public CinnamonDecorator(IBeverage beverage) : base(beverage) { }

        public override double GetCost() => base.GetCost() + 8.0;
        public override string GetDescription() => base.GetDescription() + ", Cinnamon";
    }

    //  Клиентский код
    public static class Task1
    {
        public static void Run()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine(" Кафе: оформление заказов (паттерн 'Декоратор') \n");

            // Пример 1: Coffee + Milk + Sugar
            IBeverage order1 = new SugarDecorator(new MilkDecorator(new Coffee()));
            PrintOrder(1, order1);

            // Пример 2: Tea + Milk + Cinnamon
            IBeverage order2 = new CinnamonDecorator(new MilkDecorator(new Tea()));
            PrintOrder(2, order2);

            // Пример 3: Coffee + Vanilla + Chocolate
            IBeverage order3 = new ChocolateDecorator(new VanillaDecorator(new Coffee()));
            PrintOrder(3, order3);

            // Пример 4: Coffee + Milk + Sugar + Chocolate + Cinnamon
            IBeverage order4 = new CinnamonDecorator(new ChocolateDecorator(new SugarDecorator(new MilkDecorator(new Coffee()))));
            PrintOrder(4, order4);
        }

        private static void PrintOrder(int number, IBeverage beverage)
        {
            Console.WriteLine($"[{number}] {beverage.GetDescription()} — {beverage.GetCost().ToString("C", CultureInfo.GetCultureInfo("kk-KZ"))}");
        }
    }
}

