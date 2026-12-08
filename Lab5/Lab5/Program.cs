using System;
using System.Text;

class Lab5_Methods
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        // 1. Простий метод без параметрів
        Hello();

        // 2. Метод із параметрами (виклик кілька разів з різними аргументами)
        GreetUser("Максим");
        GreetUser("Олена");
        GreetUser("Андрій");

        // 3. Метод, який повертає значення
        int product = Multiply(6, 7);
        Console.WriteLine($"Добуток 6 * 7 = {product}");

        // 4. Використання out-параметра (та приклад ref для порівняння)
        Square(5, out int squaredValue);
        Console.WriteLine($"Квадрат числа 5 (через out): {squaredValue}");

        int bonus = 10;
        AddBonus(ref bonus, 15);
        Console.WriteLine($"Значення bonus після AddBonus (через ref): {bonus}");

        // 5. Метод з умовами і циклами (сума парних елементів масиву)
        int[] nums = { 3, 8, 12, 5, 20, 7 };
        int evenSum = SumEven(nums);
        Console.WriteLine($"Сума парних елементів масиву: {evenSum}");

        // 6. Додаткове завдання: мінімум, максимум і середнє з трьох чисел
        double a = 14, b = 4, c = 9;
        Console.WriteLine($"Для чисел {a}, {b}, {c}:");
        Console.WriteLine($"Мінімальне: {MinOfThree(a, b, c)}");
        Console.WriteLine($"Максимальне: {MaxOfThree(a, b, c)}");
        Console.WriteLine($"Середнє арифметичне: {AverageOfThree(a, b, c):F2}");
    }

    // Метод без параметрів і без повернення значення
    static void Hello()
    {
        Console.WriteLine("Hello, World!");
    }

    // Метод з одним параметром типу string
    static void GreetUser(string name)
    {
        Console.WriteLine("Hello, " + name + "!");
    }

    // Метод, що повертає добуток двох цілих чисел
    static int Multiply(int a, int b)
    {
        return a * b;
    }

    // Метод обчислює квадрат числа та записує результат у вихідний параметр out
    static void Square(int value, out int result)
    {
        result = value * value;
    }

    // Додатковий приклад ref: змінна має бути ініціалізована до виклику і може змінюватися всередині
    static void AddBonus(ref int currentValue, int delta)
    {
        currentValue += delta;
    }

    // Метод приймає масив і повертає суму парних чисел
    static int SumEven(int[] numbers)
    {
        int sum = 0;
        foreach (int n in numbers)
        {
            if (n % 2 == 0)
            {
                sum += n;
            }
        }
        return sum;
    }

    // Мінімальне число з трьох
    static double MinOfThree(double x, double y, double z)
    {
        double min = x;
        if (y < min) min = y;
        if (z < min) min = z;
        return min;
    }

    // Максимальне число з трьох
    static double MaxOfThree(double x, double y, double z)
    {
        double max = x;
        if (y > max) max = y;
        if (z > max) max = z;
        return max;
    }

    // Середнє арифметичне трьох чисел
    static double AverageOfThree(double x, double y, double z)
    {
        return (x + y + z) / 3.0;
    }
}