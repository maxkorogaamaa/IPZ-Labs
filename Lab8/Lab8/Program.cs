using System;
using System.Text;

// 1. Інтерфейс взаємодії та класи Door, Chest, NPC
interface IInteractable
{
    void Interact();
}

class Door : IInteractable
{
    private bool isOpen;

    public void Interact()
    {
        isOpen = !isOpen;
        Console.WriteLine(isOpen ? "Door opened." : "Door closed.");
    }
}

class Chest : IInteractable
{
    public void Interact()
    {
        Console.WriteLine("Chest opened: you found gold coins and a potion!");
    }
}

class NPC : IInteractable
{
    public string Name { get; set; }

    public NPC(string name)
    {
        Name = name;
    }

    public void Talk()
    {
        Console.WriteLine($"{Name} says: \"Be careful in the dark ruins!\"");
    }

    public void Interact()
    {
        Talk();
    }
}

// 2. Абстрактний клас Shape та фігури Circle і Rectangle
abstract class Shape
{
    public abstract double GetArea();
}

class Circle : Shape
{
    public double Radius { get; set; }

    public Circle(double radius)
    {
        Radius = radius;
    }

    public override double GetArea()
    {
        return Math.PI * Radius * Radius;
    }
}

class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public override double GetArea()
    {
        return Width * Height;
    }
}

class Lab8_IndependentWork
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        // Взаємодія через IInteractable (включно з NPC)
        Console.WriteLine("=== Взаємодія з об'єктами (IInteractable) ===");
        IInteractable[] interactables = new IInteractable[]
        {
            new Door(),
            new Chest(),
            new NPC("Old Merchant")
        };

        foreach (IInteractable item in interactables)
        {
            item.Interact();
        }

        // Обчислення площ через масив Shape[]
        Console.WriteLine("\n=== Площі фігур (Shape[]) ===");
        Shape[] shapes = new Shape[]
        {
            new Circle(5.0),
            new Rectangle(4.0, 6.5),
            new Circle(2.5)
        };

        foreach (Shape shape in shapes)
        {
            Console.WriteLine($"{shape.GetType().Name} area = {shape.GetArea():F2}");
        }
    }
}