using System;

class Lab3_IndependentWork
{
    static void Main()
    {
        // 1. Парне чи непарне число
        Console.Write("Enter an integer to check even/odd: ");
        if (int.TryParse(Console.ReadLine(), out int number))
        {
            if (number % 2 == 0)
                Console.WriteLine($"{number} is even (парне).");
            else
                Console.WriteLine($"{number} is odd (непарне).");
        }

        // 2. Сума чисел від 1 до N
        Console.Write("Enter N for sum from 1 to N: ");
        if (int.TryParse(Console.ReadLine(), out int n) && n >= 1)
        {
            int sumToN = 0;
            for (int i = 1; i <= n; i++)
            {
                sumToN += i;
            }
            Console.WriteLine($"Sum from 1 to {n} = {sumToN}");
        }

        // 3. Пора року за номером місяця (1..12) через switch
        Console.Write("Enter month number (1-12): ");
        if (int.TryParse(Console.ReadLine(), out int month))
        {
            switch (month)
            {
                case 12:
                case 1:
                case 2:
                    Console.WriteLine("Season: Winter (Зима)");
                    break;
                case 3:
                case 4:
                case 5:
                    Console.WriteLine("Season: Spring (Весна)");
                    break;
                case 6:
                case 7:
                case 8:
                    Console.WriteLine("Season: Summer (Літо)");
                    break;
                case 9:
                case 10:
                case 11:
                    Console.WriteLine("Season: Autumn (Осінь)");
                    break;
                default:
                    Console.WriteLine("Invalid month number (повинно бути від 1 до 12).");
                    break;
            }
        }

        // 4. Таблиця множення на 5
        Console.WriteLine("Multiplication table for 5:");
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"5 x {i} = {5 * i}");
        }
    }
}