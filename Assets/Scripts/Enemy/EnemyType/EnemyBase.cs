using Enemy;
using UnityEngine;
using UnityEngine.AI;

public abstract class EnemyBase : MonoBehaviour
{
    [Header("组件引用")]
    protected NavMeshAgent agent;
    protected Animator anim;
    protected Transform player;

    [Header("数据")]
    public EnemyData data;

    protected int currentHp;
    [Header("状态")]
    protected EnemyState currentState = EnemyState.Walk;
    public bool IsAlive => currentHp > 0;
    public float RotationSpeed =10f;

    protected virtual void Start() {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (data != null)
        {
            currentHp = data.maxHp;
            agent.speed = data.walkSpeed;
        }
        InitState();
    }

    protected virtual void Update() {
        if (!IsAlive) return;

        UpdateState();
        UpdateAnimation();
    }

    /// <summary>
    /// 初始化状态（子类重写）
    /// </summary>
    protected abstract void InitState();
    /// <summary>
    /// 更新状态逻辑（子类重写）
    /// </summary>
    protected abstract void UpdateState();

    /// <summary>
    /// 设置怪物数据
    /// </summary>
    public void SetData(EnemyData enemyData) {
        data = enemyData;
        currentHp = data.maxHp;
    }

    /// <summary>
    /// 受到伤害
    /// </summary>
    public virtual void TakeDamage(int damage) {
        if (!IsAlive) return;

        currentHp -= damage;

        if (anim != null)
            anim.SetTrigger("Hit");

        if (currentHp <= 0)
            Die();
    }

    /// <summary>
    /// 死亡
    /// </summary>
    protected virtual void Die() {
        if (currentState == EnemyState.Die) return;
        currentState = EnemyState.Die;
        if (anim != null)  
        {
            anim.SetTrigger("Die");
        }
        if (agent != null)  
        {
            agent.isStopped = true;
        }

        OnDeath();
    }
    protected virtual void OnDeath() {
    
    }
    /// <summary>
    /// 检查是否在追击范围内
    /// </summary>
    protected bool IsPlayerInChaseRange() {
        if (player == null) return false;
        float distance = Vector3.Distance(transform.position, player.position);
        return distance < data.chaseRange;
    }

    /// <summary>
    /// 面向玩家
    /// </summary>
    protected void LookAtPlayer() {
        if (player == null) return;
        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0;
        if (direction != Vector3.zero) {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * RotationSpeed);
        }
    }
   
    protected virtual void UpdateAnimation() {
        if (anim == null) return;
        float speed = agent.velocity.magnitude;
        anim.SetFloat("Speed", speed);
        anim.SetBool("IsDead", !!IsAlive);
    }
}
