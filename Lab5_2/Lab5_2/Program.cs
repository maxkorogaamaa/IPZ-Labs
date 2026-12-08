using System;
using System.Text;

class Lab5_IndependentWork
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // 1. Перевірка простого числа
        int candidate = 29;
        Console.WriteLine($"Число {candidate} просте? {IsPrime(candidate)}");

        // 2. Найбільший елемент масиву
        int[] arr = { 12, 45, 7, 89, 23, 64 };
        Console.WriteLine($"Найбільший елемент масиву: {FindMax(arr)}");

        // 3. Кількість голосних букв у рядку
        string text = "Програмування на C#";
        Console.WriteLine($"Кількість голосних у рядку \"{text}\": {CountVowels(text)}");

        // 4. Таблиця множення для заданого числа
        PrintMultiplicationTable(7);
    }

    // Перевіряє, чи є ціле число простим
    static bool IsPrime(int number)
    {
        if (number <= 1) return false;
        if (number == 2) return true;
        if (number % 2 == 0) return false;

        int limit = (int)Math.Sqrt(number);
        for (int d = 3; d <= limit; d += 2)
        {
            if (number % d == 0)
            {
                return false;
            }
        }
        return true;
    }

    // Повертає найбільший елемент масиву
    static int FindMax(int[] numbers)
    {
        if (numbers == null || numbers.Length == 0)
            throw new ArgumentException("Масив не може бути порожнім.");

        int max = numbers[0];
        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] > max)
            {
                max = numbers[i];
            }
        }
        return max;
    }

    // Підраховує кількість голосних літер (українських та англійських) у рядку
    static int CountVowels(string input)
    {
        if (string.IsNullOrEmpty(input)) return 0;

        string vowels = "аеєиіїоуюяaeiou";
        int count = 0;

        foreach (char ch in input.ToLower())
        {
            if (vowels.Contains(ch))
            {
                count++;
            }
        }
        return count;
    }

    // Виводить таблицю множення (від 1 до 10) для заданого числа
    static void PrintMultiplicationTable(int number)
    {
        Console.WriteLine($"Таблиця множення для {number}:");
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"{number} x {i} = {number * i}");
        }
    }
}