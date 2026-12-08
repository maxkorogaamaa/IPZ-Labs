using UnityEngine;

public interface IEnemyState
{
    string StateName { get; }
    void Enter();
    void Update();
    void Exit();
}

public class EnemyPatrolState : IEnemyState
{
    private readonly EnemyFSMController enemy;
    private readonly float patrolSpeed = 2.0f;

    public EnemyPatrolState(EnemyFSMController enemy)
    {
        this.enemy = enemy;
    }

    public string StateName => "Patrol";

    public void Enter()
    {
        enemy.SetAnimationBool("IsPatrolling", true);
        Debug.Log("[Enemy FSM] -> Увійшли у стан: Patrol (патрулювання території).");
    }

    public void Update()
    {
        enemy.transform.Translate(Vector3.forward * patrolSpeed * Time.deltaTime, Space.World);
    }

    public void Exit()
    {
        enemy.SetAnimationBool("IsPatrolling", false);
        Debug.Log("[Enemy FSM] <- Вийшли зі стану: Patrol (очищення/зупинка анімації патрулювання).");
    }
}

public class EnemyChaseState : IEnemyState
{
    private readonly EnemyFSMController enemy;
    private readonly float chaseSpeed = 5.0f;

    public EnemyChaseState(EnemyFSMController enemy)
    {
        this.enemy = enemy;
    }

    public string StateName => "Chase";

    public void Enter()
    {
        enemy.SetAnimationBool("IsChasing", true);
        Debug.Log("[Enemy FSM] -> Увійшли у стан: Chase (переслідування гравця).");
    }

    public void Update()
    {
        if (enemy.playerTransform == null) return;

        Vector3 direction = (enemy.playerTransform.position - enemy.transform.position).normalized;
        direction.y = 0f;
        enemy.transform.Translate(direction * chaseSpeed * Time.deltaTime, Space.World);
    }

    public void Exit()
    {
        enemy.SetAnimationBool("IsChasing", false);
        Debug.Log("[Enemy FSM] <- Вийшли зі стану: Chase (зупинка анімації бігу/переслідування).");
    }
}

public class EnemyAttackState : IEnemyState
{
    private readonly EnemyFSMController enemy;
    private float attackCooldown = 0f;

    public EnemyAttackState(EnemyFSMController enemy)
    {
        this.enemy = enemy;
    }

    public string StateName => "Attack";

    public void Enter()
    {
        enemy.SetAnimationBool("IsAttacking", true);
        attackCooldown = 0f;
        Debug.Log("[Enemy FSM] -> Увійшли у стан: Attack (атака гравця!).");
    }

    public void Update()
    {
        attackCooldown -= Time.deltaTime;
        if (attackCooldown <= 0f)
        {
            Debug.Log("[Enemy Attack] Ворог завдає удару по гравцю!");
            attackCooldown = 1.5f;
        }
    }

    public void Exit()
    {
        enemy.SetAnimationBool("IsAttacking", false);
        Debug.Log("[Enemy FSM] <- Вийшли зі стану: Attack (скидання/зупинка анімації атаки).");
    }
}

public class EnemyFSMController : MonoBehaviour
{
    [Header("Ціль та пороги дистанції")]
    public Transform playerTransform;
    public float chaseRange = 10.0f;
    public float attackRange = 2.5f;

    [Header("Опційно: аніматор ворога")]
    [SerializeField] private Animator animator;

    private IEnemyState currentState;
    public IEnemyState PatrolState { get; private set; }
    public IEnemyState ChaseState { get; private set; }
    public IEnemyState AttackState { get; private set; }

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        PatrolState = new EnemyPatrolState(this);
        ChaseState = new EnemyChaseState(this);
        AttackState = new EnemyAttackState(this);
    }

    private void Start()
    {
        ChangeState(PatrolState);
    }

    private void Update()
    {
        if (playerTransform != null)
        {
            float distance = Vector3.Distance(transform.position, playerTransform.position);

            if (distance <= attackRange)
            {
                if (currentState != AttackState)
                    ChangeState(AttackState);
            }
            else if (distance <= chaseRange)
            {
                if (currentState != ChaseState)
                    ChangeState(ChaseState);
            }
            else
            {
                if (currentState != PatrolState)
                    ChangeState(PatrolState);
            }
        }

        currentState?.Update();
    }

    public void ChangeState(IEnemyState newState)
    {
        if (newState == null || currentState == newState)
            return;

        string prevName = currentState != null ? currentState.StateName : "None";
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();

        Debug.Log($"[FSM Transition] {prevName} => {currentState.StateName}");
    }

    public void SetAnimationBool(string paramName, bool value)
    {
        if (animator != null && animator.isActiveAndEnabled)
        {
            animator.SetBool(paramName, value);
        }
    }
}