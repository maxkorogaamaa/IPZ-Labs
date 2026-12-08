using System;
using System.Collections.Generic;
using System.Text;

class Car
{
    public string Brand { get; set; }
    public int Year { get; set; }
    public double Mileage { get; private set; }

    // Конструктор ініціалізує всі властивості автомобіля
    public Car(string brand, int year, double initialMileage)
    {
        Brand = brand;
        Year = year;
        Mileage = initialMileage >= 0 ? initialMileage : 0;
    }

    // Метод Drive збільшує пробіг на пройдену відстань
    public void Drive(double kilometers)
    {
        if (kilometers > 0)
        {
            Mileage += kilometers;
            Console.WriteLine($"{Brand} ({Year}) проїхав {kilometers} км. Поточний пробіг: {Mileage} км.");
        }
    }
}

class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }

    public Book(string title, string author, int year)
    {
        Title = title;
        Author = author;
        Year = year;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"\"{Title}\" — {Author} ({Year})");
    }
}

class Lab6_IndependentWork
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // Демонстрація класу Car
        Car myCar = new Car("Toyota Corolla", 2021, 45200);
        myCar.Drive(135.5);
        myCar.Drive(44.5);

        // Демонстрація кількох об'єктів класу Book у циклі
        List<Book> library = new List<Book>
        {
            new Book("Кобзар", "Тарас Шевченко", 1840),
            new Book("Тигролови", "Іван Багряний", 1944),
            new Book("CLR via C#", "Jeffrey Richter", 2012)
        };

        Console.WriteLine("\nКаталог книг:");
        foreach (Book book in library)
        {
            book.DisplayInfo();
        }
    }
}