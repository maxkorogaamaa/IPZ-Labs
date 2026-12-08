using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Numerics;
using System.Timers;
using UnityEngine;
using static System.Runtime.CompilerServices.RuntimeHelpers;

// =====================================================================
// 1. SINGLETON + OBSERVER: централізований менеджер подій та стану гри
// =====================================================================
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public event Action OnGameStarted;
    public event Action<string> OnEnemySpawned;
    public event Action<int> OnScoreChanged;

    public int Score { get; private set; }
    public bool IsGameRunning { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void StartGame()
    {
        IsGameRunning = true;
        Score = 0;
        Debug.Log("[GameManager] Game started!");
        OnGameStarted?.Invoke();
        OnScoreChanged?.Invoke(Score);
    }

    public void NotifyEnemySpawned(string enemyName)
    {
        OnEnemySpawned?.Invoke(enemyName);
    }

    public void AddScore(int points)
    {
        Score += points;
        OnScoreChanged?.Invoke(Score);
    }
}

// =====================================================================
// 2. OBSERVER (підписник): UI реагує на події GameManager без жорстких зв'язків
// =====================================================================
public class UIManager : MonoBehaviour
{
    private void OnEnable()
    {
        if (GameManager.Instance != null)
        {
            Subscribe();
        }
    }

    private void Start()
    {
        // На випадок, якщо UIManager увімкнувся раніше за Awake() у GameManager
        if (GameManager.Instance != null)
        {
            Unsubscribe();
            Subscribe();
        }
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void Subscribe()
    {
        GameManager.Instance.OnGameStarted += HandleGameStarted;
        GameManager.Instance.OnEnemySpawned += HandleEnemySpawned;
        GameManager.Instance.OnScoreChanged += HandleScoreChanged;
    }

    private void Unsubscribe()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.OnGameStarted -= HandleGameStarted;
        GameManager.Instance.OnEnemySpawned -= HandleEnemySpawned;
        GameManager.Instance.OnScoreChanged -= HandleScoreChanged;
    }

    private void HandleGameStarted() => Debug.Log("[UI Observer] Відображено стартовий HUD гри!");
    private void HandleEnemySpawned(string enemyName) => Debug.Log($"[UI Observer] Попередження на екрані: з'явився ворог '{enemyName}'!");
    private void HandleScoreChanged(int newScore) => Debug.Log($"[UI Observer] Оновлено лічильник очок: {newScore}");
}

// =====================================================================
// 3. STATE: поведінка ворога (Patrol / Attack залежно від дистанції до гравця)
// =====================================================================
public interface IEnemyBehaviorState
{
    string Name { get; }
    void Enter(EnemyAI enemy);
    void Tick(EnemyAI enemy);
    void Exit(EnemyAI enemy);
}

public class EnemyPatrolBehavior : IEnemyBehaviorState
{
    public string Name => "Patrol";

    public void Enter(EnemyAI enemy) => Debug.Log($"[{enemy.name}] Перехід у стан: Patrol (патрулювання).");

    public void Tick(EnemyAI enemy)
    {
        enemy.transform.Rotate(Vector3.up, 45f * Time.deltaTime);
    }

    public void Exit(EnemyAI enemy) => Debug.Log($"[{enemy.name}] Вихід зі стану Patrol.");
}

public class EnemyAttackBehavior : IEnemyBehaviorState
{
    private float attackTimer;
    public string Name => "Attack";

    public void Enter(EnemyAI enemy)
    {
        attackTimer = 0f;
        Debug.Log($"[{enemy.name}] Перехід у стан: Attack (атака гравця!).");
    }

    public void Tick(EnemyAI enemy)
    {
        attackTimer -= Time.deltaTime;
        if (attackTimer <= 0f)
        {
            Debug.Log($"[{enemy.name}] Атакує гравця!");
            attackTimer = 1.5f;
        }
    }

    public void Exit(EnemyAI enemy) => Debug.Log($"[{enemy.name}] Вихід зі стану Attack.");
}

public class EnemyAI : MonoBehaviour
{
    public Transform targetPlayer;
    public float attackDistance = 4.0f;

    private IEnemyBehaviorState currentState;
    private readonly IEnemyBehaviorState patrolState = new EnemyPatrolBehavior();
    private readonly IEnemyBehaviorState attackState = new EnemyAttackBehavior();

    private void Start()
    {
        ChangeState(patrolState);
    }

    private void Update()
    {
        if (targetPlayer != null)
        {
            float dist = Vector3.Distance(transform.position, targetPlayer.position);
            if (dist <= attackDistance && currentState != attackState)
                ChangeState(attackState);
            else if (dist > attackDistance && currentState != patrolState)
                ChangeState(patrolState);
        }

        currentState?.Tick(this);
    }

    public void ChangeState(IEnemyBehaviorState nextState)
    {
        if (nextState == null || currentState == nextState) return;
        currentState?.Exit(this);
        currentState = nextState;
        currentState.Enter(this);
    }
}

// =====================================================================
// 4. FACTORY: гнучке створення ворогів без прив'язки клієнта до деталей спавну
// =====================================================================
public class EnemyFactory
{
    private int counter = 0;

    public EnemyAI CreateEnemy(GameObject prefab, Vector3 position, Transform playerTarget)
    {
        counter++;
        GameObject enemyObj;

        if (prefab != null)
        {
            enemyObj = UnityEngine.Object.Instantiate(prefab, position, Quaternion.identity);
        }
        else
        {
            enemyObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            enemyObj.transform.position = position;
            Renderer r = enemyObj.GetComponent<Renderer>();
            if (r != null) r.material.color = Color.red;
        }

        enemyObj.name = $"Enemy_{counter}";
        EnemyAI ai = enemyObj.GetComponent<EnemyAI>();
        if (ai == null)
            ai = enemyObj.AddComponent<EnemyAI>();

        ai.targetPlayer = playerTarget;
        return ai;
    }
}

// =====================================================================
// 5. COMMAND: історія дій гравця (переміщення / атака) та Undo
// =====================================================================
public interface IGameCommand
{
    string Description { get; }
    void Execute();
    void Undo();
}

public class PlayerMoveCommand : IGameCommand
{
    private readonly Transform player;
    private readonly Vector3 delta;

    public string Description => $"Переміщення гравця на {delta}";

    public PlayerMoveCommand(Transform player, Vector3 delta)
    {
        this.player = player;
        this.delta = delta;
    }

    public void Execute() => player.position += delta;
    public void Undo() => player.position -= delta;
}

public class PlayerAttackCommand : IGameCommand
{
    private readonly int scoreReward;

    public string Description => $"Атака гравця (+{scoreReward} очок)";

    public PlayerAttackCommand(int scoreReward = 10)
    {
        this.scoreReward = scoreReward;
    }

    public void Execute()
    {
        Debug.Log("[Command] Гравець виконує атаку!");
        GameManager.Instance?.AddScore(scoreReward);
    }

    public void Undo()
    {
        Debug.Log("[Command] Скасовано атаку гравця (відкат очок).");
        GameManager.Instance?.AddScore(-scoreReward);
    }
}

public class CommandInvoker
{
    private readonly Stack<IGameCommand> history = new Stack<IGameCommand>();

    public void ExecuteCommand(IGameCommand command)
    {
        command.Execute();
        history.Push(command);
        Debug.Log($"[CommandInvoker] Виконано: {command.Description} (в історії: {history.Count})");
    }

    public void UndoLast()
    {
        if (history.Count == 0)
        {
            Debug.Log("[CommandInvoker] Історія дій порожня.");
            return;
        }

        IGameCommand last = history.Pop();
        last.Undo();
        Debug.Log($"[CommandInvoker] Скасовано (Undo): {last.Description} (залишилось: {history.Count})");
    }
}

// =====================================================================
// 6. FACADE: єдиний простий API для всієї ігрової архітектури
// =====================================================================
public class GameFacade : MonoBehaviour
{
    [Header("Посилання на сцені")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private GameObject enemyPrefab;

    private EnemyFactory enemyFactory;
    private CommandInvoker commandInvoker;
    private int spawnOffsetIndex = 0;

    private void Awake()
    {
        enemyFactory = new EnemyFactory();
        commandInvoker = new CommandInvoker();
    }

    private void Start()
    {
        StartGame();
        Debug.Log("Керування: [WASD] Рух гравця, [Space] Атака, [E] SpawnEnemy, [Z] UndoLastAction, [G] StartGame");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.G)) StartGame();
        if (Input.GetKeyDown(KeyCode.E)) SpawnEnemy();
        if (Input.GetKeyDown(KeyCode.Z)) UndoLastAction();

        if (playerTransform != null)
        {
            if (Input.GetKeyDown(KeyCode.W)) ExecutePlayerAction(new PlayerMoveCommand(playerTransform, Vector3.forward));
            if (Input.GetKeyDown(KeyCode.S)) ExecutePlayerAction(new PlayerMoveCommand(playerTransform, Vector3.back));
            if (Input.GetKeyDown(KeyCode.A)) ExecutePlayerAction(new PlayerMoveCommand(playerTransform, Vector3.left));
            if (Input.GetKeyDown(KeyCode.D)) ExecutePlayerAction(new PlayerMoveCommand(playerTransform, Vector3.right));
            if (Input.GetKeyDown(KeyCode.Space)) ExecutePlayerAction(new PlayerAttackCommand(10));
        }
    }

    public void StartGame()
    {
        GameManager.Instance?.StartGame();
    }

    public void SpawnEnemy()
    {
        Vector3 pos = new Vector3(spawnOffsetIndex * 2.5f, 0f, 5f);
        spawnOffsetIndex++;

        EnemyAI enemy = enemyFactory.CreateEnemy(enemyPrefab, pos, playerTransform);
        GameManager.Instance?.NotifyEnemySpawned(enemy.name);
    }

    public void ExecutePlayerAction(IGameCommand command)
    {
        commandInvoker.ExecuteCommand(command);
    }

    public void UndoLastAction()
    {
        commandInvoker.UndoLast();
    }
}