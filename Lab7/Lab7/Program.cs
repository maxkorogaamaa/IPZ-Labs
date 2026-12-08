using System;
using System.Text;

class Vehicle
{
    public string Brand { get; set; }

    public Vehicle(string brand)
    {
        Brand = brand;
    }

    public virtual void Move()
    {
        Console.Write($"{Brand}: транспортний засіб починає рух — ");
    }
}

class Car : Vehicle
{
    public int EnginePower { get; set; }

    public Car(string brand, int enginePower) : base(brand)
    {
        EnginePower = enginePower;
    }

    public override void Move()
    {
        base.Move(); // спільна логіка з базового класу
        Console.WriteLine($"автомобіль їде по шосе (потужність двигуна: {EnginePower} к.с.).");
    }
}

class Bicycle : Vehicle
{
    public int NumberOfGears { get; set; }

    public Bicycle(string brand, int numberOfGears) : base(brand)
    {
        NumberOfGears = numberOfGears;
    }

    public override void Move()
    {
        base.Move(); // спільна логіка з базового класу
        Console.WriteLine($"велосипед їде велодоріжкою (кількість передач: {NumberOfGears}).");
    }
}

class Lab7_IndependentWork
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Vehicle[] garage = new Vehicle[]
        {
            new Car("Mazda 6", 192),
            new Bicycle("Trek Marlin", 21),
            new Car("Audi A4", 249),
            new Bicycle("Giant Talon", 18)
        };

        Console.WriteLine("Демонстрація руху транспорту (Vehicle[]):");
        foreach (Vehicle v in garage)
        {
            v.Move();
        }
    }
}