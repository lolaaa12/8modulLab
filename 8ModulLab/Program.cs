using System;
using CafeOrderDecorator;
// using PaymentAdapterExample;  // для Task2

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Запуск второго задания
        //Task2.Run();
        Task1.Run();

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}
