using UnityEngine;

public class EnemyStats : MonoBehaviour
{
    public string enemyName = "Orc";
    public int health = 120;
    public float moveSpeed = 3.2f;
    public int attackPower = 20;
    public int bonusDamage = 5;

    void Start()
    {
        // Обчислення підсумкової шкоди за допомогою арифметичного оператора
        int totalDamage = attackPower + bonusDamage;

        // Вивід у форматі з методички (якщо attackPower = 20, bonusDamage = 5 -> "Enemy Orc deals 25 damage")
        Debug.Log("Enemy " + enemyName + " deals " + totalDamage + " damage");

        // Додатково можна вивести поточний стан ворога
        Debug.Log("Status -> Name: " + enemyName + ", HP: " + health + ", Speed: " + moveSpeed);
    }
}