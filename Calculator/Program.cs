using System;

class Program
{
    static double a = 0, b = 0;

    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"Текущие значения: A = {a}, B = {b}");
            Console.WriteLine("Выберите операцию:");
            Console.WriteLine("1 - ввести A");
            Console.WriteLine("2 - ввести B");
            Console.WriteLine("3 - выполнить +");
            Console.WriteLine("4 - выполнить -");
            Console.WriteLine("5 - выполнить *");
            Console.WriteLine("6 - выполнить /");
            Console.WriteLine("0 - выход");
            Console.Write("Ваш выбор: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Введите A: ");
                    a = double.Parse(Console.ReadLine());
                    break;
                case "2":
                    Console.Write("Введите B: ");
                    b = double.Parse(Console.ReadLine());
                    break;                
                case "3":
                    Console.WriteLine($"{a} + {b} = {a + b}");
                    Console.ReadKey();
                    break;                
                case "4":
                    Console.WriteLine($"{a} - {b} = {a - b}");
                    Console.ReadKey();
                    break;                
                case "5":
                    Console.WriteLine($"{a} * {b} = {a * b}");
                    Console.ReadKey();
                    break;                
                case "6":
                    if (b != 0)
                        Console.WriteLine($"{a} / {b} = {a / b}");
                    else
                        Console.WriteLine("Ошибка: деление на ноль!");
                    Console.ReadKey();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Операция будет реализована позже");
                    Console.ReadKey();
                    break;
            }
        }
    }
}