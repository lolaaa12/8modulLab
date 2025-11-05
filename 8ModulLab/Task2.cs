using System;
using System.Globalization;

namespace PaymentAdapterExample
{
    // 1 Интерфейс для всех платёжных систем
    public interface IPaymentProcessor
    {
        void ProcessPayment(double amount);
        void RefundPayment(double amount);
    }

    // 2 Внутренняя платёжная система
    public class InternalPaymentProcessor : IPaymentProcessor
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($" Processing payment of {amount.ToString("C", CultureInfo.GetCultureInfo("en-US"))} via Internal System.");
        }

        public void RefundPayment(double amount)
        {
            Console.WriteLine($"↩ Refunding payment of {amount.ToString("C", CultureInfo.GetCultureInfo("en-US"))} via Internal System.");
        }
    }

    // 3 Внешняя платёжная система A
    public class ExternalPaymentSystemA
    {
        public void MakePayment(double amount)
        {
            Console.WriteLine($" Making payment of {amount.ToString("C", CultureInfo.GetCultureInfo("en-US"))} via External Payment System A.");
        }

        public void MakeRefund(double amount)
        {
            Console.WriteLine($" Making refund of {amount.ToString("C", CultureInfo.GetCultureInfo("en-US"))} via External Payment System A.");
        }
    }

    // Внешняя платёжная система B
    public class ExternalPaymentSystemB
    {
        public void SendPayment(double amount)
        {
            Console.WriteLine($" Sending payment of {amount.ToString("C", CultureInfo.GetCultureInfo("en-US"))} via External Payment System B.");
        }

        public void ProcessRefund(double amount)
        {
            Console.WriteLine($"Processing refund of {amount.ToString("C", CultureInfo.GetCultureInfo("en-US"))} via External Payment System B.");
        }
    }

    //  Адаптер для системы A
    public class PaymentAdapterA : IPaymentProcessor
    {
        private ExternalPaymentSystemA _externalSystemA;

        public PaymentAdapterA(ExternalPaymentSystemA externalSystemA)
        {
            _externalSystemA = externalSystemA;
        }

        public void ProcessPayment(double amount)
        {
            _externalSystemA.MakePayment(amount);
        }

        public void RefundPayment(double amount)
        {
            _externalSystemA.MakeRefund(amount);
        }
    }

    // Адаптер для системы B
    public class PaymentAdapterB : IPaymentProcessor
    {
        private ExternalPaymentSystemB _externalSystemB;

        public PaymentAdapterB(ExternalPaymentSystemB externalSystemB)
        {
            _externalSystemB = externalSystemB;
        }

        public void ProcessPayment(double amount)
        {
            _externalSystemB.SendPayment(amount);
        }

        public void RefundPayment(double amount)
        {
            _externalSystemB.ProcessRefund(amount);
        }
    }

    // Логика выбора платёжной системы
    public static class PaymentSelector
    {
        public static IPaymentProcessor ChooseProcessor(string region, string currency)
        {
            if (region == "KZ" && currency == "KZT")
            {
                Console.WriteLine(" Выбрана внутренняя платёжная система (Internal).");
                return new InternalPaymentProcessor();
            }
            else if (region == "US" || currency == "USD")
            {
                Console.WriteLine(" Выбрана внешняя система A (Payment System A).");
                return new PaymentAdapterA(new ExternalPaymentSystemA());
            }
            else
            {
                Console.WriteLine(" Выбрана внешняя система B (Payment System B).");
                return new PaymentAdapterB(new ExternalPaymentSystemB());
            }
        }
    }

    // 6 Клиентский код
    public static class Task2
    {
        public static void Run()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine(" Система оплаты заказов (паттерн 'Адаптер') \n");

            // Пример 1 — Казахстан, тенге → внутренняя система
            IPaymentProcessor processor1 = PaymentSelector.ChooseProcessor("KZ", "KZT");
            processor1.ProcessPayment(15000);
            processor1.RefundPayment(3000);
            Console.WriteLine();

            // Пример 2 — США, доллары → внешняя система A
            IPaymentProcessor processor2 = PaymentSelector.ChooseProcessor("US", "USD");
            processor2.ProcessPayment(200.0);
            processor2.RefundPayment(50.0);
            Console.WriteLine();

            // Пример 3 — Европа, евро → внешняя система B
            IPaymentProcessor processor3 = PaymentSelector.ChooseProcessor("EU", "EUR");
            processor3.ProcessPayment(500.0);
            processor3.RefundPayment(120.0);
        }
    }
}
