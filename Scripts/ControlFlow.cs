using System;

class Lab3_ControlFlow
{
    static void Main()
    {
        // 1. Проста умова if та альтернативна гілка if...else
        int score = 15;
        if (score > 10)
        {
            Console.WriteLine($"Score is {score}: greater than 10!");
        }
        else
        {
            Console.WriteLine($"Score is {score}: 10 or less.");
        }

        // Перевірка ще одного значення score (наприклад, 10)
        score = 10;
        if (score > 10)
        {
            Console.WriteLine($"Score is {score}: greater than 10!");
        }
        else
        {
            Console.WriteLine($"Score is {score}: 10 or less.");
        }

        // 2. Конструкція switch-case для вибору рівня
        int level = 2;
        switch (level)
        {
            case 1:
                Console.WriteLine("Level: Easy");
                break;
            case 2:
                Console.WriteLine("Level: Medium");
                break;
            case 3:
                Console.WriteLine("Level: Hard");
                break;
            default:
                Console.WriteLine("Invalid level");
                break;
        }

        // 3. Цикл for (від 1 до 5) та цикл while (у зворотному порядку: від 5 до 1)
        Console.WriteLine("For loop (1 to 5):");
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine(i);
        }

        Console.WriteLine("While loop (5 down to 1):");
        int count = 5;
        while (count >= 1)
        {
            Console.WriteLine(count);
            count--;
        }

        // 4. Цикл do...while: запитує числа, поки користувач не введе 0
        int inputNumber;
        do
        {
            Console.Write("Enter a number (0 to exit): ");
            string? rawInput = Console.ReadLine();

            if (!int.TryParse(rawInput, out inputNumber))
            {
                Console.WriteLine("Please enter a valid integer.");
                inputNumber = -1; // щоб цикл не завершився при некоректному вводі
                continue;
            }

            Console.WriteLine("You entered: " + inputNumber);
        } while (inputNumber != 0);

        // 5. Додаткове завдання: сума парних чисел від 1 до 50
        int evenSum = 0;
        for (int i = 1; i <= 50; i++)
        {
            if (i % 2 == 0)
            {
                evenSum += i;
            }
        }
        Console.WriteLine("Sum of even numbers from 1 to 50: " + evenSum);
    }
}