using System;
using System.Collections.Generic;
using System.Text;

class Lab4_IndependentWork
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        // 1. Найменше значення у масиві
        int[] values = { 42, 19, 8, 73, 15, 27 };
        int min = values[0];
        for (int i = 1; i < values.Length; i++)
        {
            if (values[i] < min)
            {
                min = values[i];
            }
        }
        Console.WriteLine("Найменше значення у масиві: " + min);

        // 2. Список із 10 випадкових чисел та сортування Sort()
        Random rng = new Random();
        List<int> randomNumbers = new List<int>();
        for (int i = 0; i < 10; i++)
        {
            randomNumbers.Add(rng.Next(1, 101));
        }

        Console.WriteLine("Випадкові числа до сортування: " + string.Join(", ", randomNumbers));
        randomNumbers.Sort();
        Console.WriteLine("Випадкові числа після Sort(): " + string.Join(", ", randomNumbers));

        // 3. Сума парних чисел у масиві
        int evenSum = 0;
        foreach (int v in values)
        {
            if (v % 2 == 0)
            {
                evenSum += v;
            }
        }
        Console.WriteLine("Сума парних чисел у масиві values: " + evenSum);

        // 4. Об'єднання двох списків в один
        List<string> groupA = new List<string> { "Олег", "Марія" };
        List<string> groupB = new List<string> { "Іван", "Софія", "Максим" };

        List<string> allStudents = new List<string>(groupA);
        allStudents.AddRange(groupB);

        Console.WriteLine("Об'єднаний список: " + string.Join(", ", allStudents));
    }
}