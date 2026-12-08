using UnityEngine;

// Інтерфейс стратегії руху
public interface IMovementStrategy
{
    string Name { get; }
    void Move(Transform enemyTransform, float deltaTime);
}

// 1. Повільна стратегія
public class SlowMovement : IMovementStrategy
{
    public string Name => "Повільна (Slow)";
    private readonly float speed = 1.5f;

    public void Move(Transform enemyTransform, float deltaTime)
    {
        enemyTransform.Translate(Vector3.forward * speed * deltaTime, Space.World);
        Debug.Log($"[{Name}] Ворог повільно просувається вперед зі швидкістю {speed} м/с.");
    }
}

// 2. Швидка стратегія
public class FastMovement : IMovementStrategy
{
    public string Name => "Швидка (Fast)";
    private readonly float speed = 7.0f;

    public void Move(Transform enemyTransform, float deltaTime)
    {
        enemyTransform.Translate(Vector3.forward * speed * deltaTime, Space.World);
        Debug.Log($"[{Name}] Ворог швидко біжить вперед зі швидкістю {speed} м/с!");
    }
}

// 3. Стратегія руху ривками
public class DashMovement : IMovementStrategy
{
    public string Name => "Ривками (Dash)";
    private readonly float dashDistance = 3.0f;
    private float timer = 0f;
    private readonly float dashInterval = 1.0f;

    public void Move(Transform enemyTransform, float deltaTime)
    {
        timer += deltaTime;
        if (timer >= dashInterval)
        {
            enemyTransform.Translate(Vector3.forward * dashDistance, Space.World);
            timer = 0f;
            Debug.Log($"[{Name}] Ворог робить різкий ривок на {dashDistance} м!");
        }
    }
}

// Контекст ворога
public class EnemyMovementController : MonoBehaviour
{
    private IMovementStrategy currentStrategy;

    private void Start()
    {
        SetMovementStrategy(new SlowMovement());
        Debug.Log("Рух ворога — клавіші: [Z] Повільно, [X] Швидко, [C] Ривками");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z))
            SetMovementStrategy(new SlowMovement());
        else if (Input.GetKeyDown(KeyCode.X))
            SetMovementStrategy(new FastMovement());
        else if (Input.GetKeyDown(KeyCode.C))
            SetMovementStrategy(new DashMovement());

        currentStrategy?.Move(transform, Time.deltaTime);
    }

    public void SetMovementStrategy(IMovementStrategy strategy)
    {
        currentStrategy = strategy;
        Debug.Log("Нова стратегія руху ворога: " + currentStrategy.Name);
    }
}