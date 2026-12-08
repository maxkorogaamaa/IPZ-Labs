using UnityEngine;

public class DataTypes : MonoBehaviour
{
    // Основні змінні різних типів
    public int health = 100;
    public float speed = 5.5f;
    public string playerName = "Alex";
    public bool isAlive = true;

    // Два числа для арифметичних операцій
    public int numA = 12;
    public int numB = 4;

    void Start()
    {
        // Вивід значень змінних
        Debug.Log("Player Name: " + playerName);
        Debug.Log("Health: " + health);
        Debug.Log("Speed: " + speed);
        Debug.Log("Is Alive (initial): " + isAlive);

        // Арифметичні обчислення (сума, різниця, добуток)
        int sum = numA + numB;
        int diff = numA - numB;
        int product = numA * numB;

        Debug.Log("Sum (" + numA + " + " + numB + "): " + sum);
        Debug.Log("Difference (" + numA + " - " + numB + "): " + diff);
        Debug.Log("Product (" + numA + " * " + numB + "): " + product);

        // Логічна перевірка: чи здоров'я більше 0
        bool isHealthPositive = health > 0;
        Debug.Log("Is health > 0? " + isHealthPositive);

        // Об'єднання рядків через '+'
        string statusMessage = "Hero " + playerName + " moves at speed " + speed;
        Debug.Log(statusMessage);
    }
}