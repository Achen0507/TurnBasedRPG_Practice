using Enemy;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PatrolEnemy : EnemyBase
{

    [Header("怪物数据")]
    public EnemyData enemyData;  
    public Vector3 enemyIdPosition;

    [Header("唯一ID（手动填写，同一场景不要重复）")]
    public int fixedMonsterId = 0;
    private int monsterId;

    [Header("巡逻设置")]
    public Vector3[] patrolPositions;
    public float waitTimeAtPoint = 1f; // 在每个巡逻点的等待时间

    [Header("追击限制")]
    public float chaseRange = 5f;      // 开始追击的距离
    public float maxChaseDistance = 20f; // 最远追多远（从出生点算起）

    private int currentPatrolIndex = 0;
    private float waitTimer = 0f;
    private bool isWaiting = false;
    private Vector3 startPosition;

    public int MonsterId
    {
        get => fixedMonsterId;  // 直接返回固定 ID
        set => fixedMonsterId = value;
    }
    protected override void Start()
    {
        Debug.Log($"PatrolEnemy Start: {gameObject.name}, monsterId={fixedMonsterId}");
        if (fixedMonsterId == 0)
        {
            Destroy(gameObject);
            return;
        }
        monsterId = fixedMonsterId;


        bool isDead = GameManager.Instance.IsMonsterDead(monsterId);

        if (isDead)
        {
            Destroy(gameObject);
            return;
        }

        // 禁用 BattleUnit
        var battleUnit = GetComponent<EnemyBattleUnit>();
        if (battleUnit != null)
        {
            battleUnit.enabled = false;
        }

        base.data = enemyData;
        base.Start();
        startPosition = transform.position;
    }
  
    public void SetMonsterId(int id)
    {
        monsterId = id;
    }

    public int GetMonsterId()
    {
        return monsterId;
    }

    protected override void InitState()
    {
     
        if (patrolPositions != null && patrolPositions.Length > 0)
        {
            currentState = EnemyState.Walk;
            MoveToNextPatrolPoint();
        }
        else {
            currentState = EnemyState.Idle;
        }
    }
    public void ResetState()
    {
        if (data != null)
            currentHp = data.maxHp;

        currentState = EnemyState.Walk;
        isWaiting = false;
        waitTimer = 0f;
        if (agent != null) agent.enabled = true;
    }
    /// <summary>
    /// 从保存的坐标恢复巡逻点
    /// </summary>
    public void RestorePatrolPoints(Vector3[] positions)
    {
        if (positions == null || positions.Length == 0) return;
        patrolPositions = positions;
        currentPatrolIndex = 0;

        // 如果有巡逻点，切换到巡逻状态
        if (patrolPositions.Length > 0)
        {
            currentState = EnemyState.Walk;
            MoveToNextPatrolPoint();
        }
    }

    /// <summary>
    /// 设置巡逻点
    /// </summary>
    public void SetPatrolPoints(Transform[] points)
    {
        if (points == null || points.Length == 0) return;

        patrolPositions = new Vector3[points.Length];
        for (int i = 0; i < points.Length; i++)
        {
            if (points[i] != null)
                patrolPositions[i] = points[i].position;
        }

        if (patrolPositions.Length > 0)
        {
            currentPatrolIndex = 0;
            currentState = EnemyState.Walk;
            agent.speed = data.walkSpeed;
            MoveToNextPatrolPoint();
        }
    }

    protected override void UpdateState()
    {
        switch (currentState)
        {
            case Enemy.EnemyState.Walk:
                UpdateWalk();
                break;
            case Enemy.EnemyState.Chase:
                UpdateChase();
                break;
            case EnemyState.Die:
                // 死亡状态，什么都不做，等待销毁
                break;
        }

        if (currentState == EnemyState.Die) return;
        bool shouldChase = IsPlayerInRange(chaseRange) && IsWithinStartDistance();
        if (shouldChase && currentState != EnemyState.Chase)
        {
            if (currentState != EnemyState.Chase)
            {
                currentState = EnemyState.Chase;
                agent.speed = data.chaseSpeed;
            }
        }
        else if (!shouldChase && currentState == EnemyState.Chase)
        {
            currentState = EnemyState.Walk;
            agent.speed = data.walkSpeed;
            GoBackToPatrol();
        }
    }

    private void UpdateWalk()
    {
        if (!IsWithinStartDistance()) {
            agent.SetDestination(startPosition);
            agent.isStopped = false;

            // 已经回到出生点附近
            if (Vector3.Distance(transform.position, startPosition) < 1f) {
                // 重置巡逻路线
                currentPatrolIndex = 0;
                MoveToNextPatrolPoint();
            }
            return;
        }

        if (isWaiting)
        {
            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0)
            {
                isWaiting = false;
                MoveToNextPatrolPoint();
            }
            return;
        }

        // 检查是否到达巡逻点
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            isWaiting = true;
            waitTimer = waitTimeAtPoint; 
            agent.isStopped = true;
        }
        else {
            agent.isStopped = false;
        }
    }

    private void UpdateChase() {
        if (player == null) return;
        agent.SetDestination(player.position);
        agent.isStopped = false;
    }

    /// <summary>
    /// 回到巡逻路线
    /// </summary>
    private void GoBackToPatrol()
    {
        if (patrolPositions != null && patrolPositions.Length > 0)
        {
            MoveToNextPatrolPoint();
        }
    }

    private void MoveToNextPatrolPoint()
    { 
        if (patrolPositions == null || patrolPositions.Length == 0) return;

        Vector3 targetPoint = patrolPositions[currentPatrolIndex];
        agent.SetDestination(targetPoint);
        agent.isStopped = false;

        currentPatrolIndex = (currentPatrolIndex + 1) % patrolPositions.Length;
    } 

    /// <summary>
    /// 检查玩家是否在指定距离内
    /// </summary>
    private bool IsPlayerInRange(float range)
    {
        if (player == null) return false;
        float distance = Vector3.Distance(transform.position, player.position);
        return distance <= range;
    }

    /// <summary>
    /// 检查是否还在出生点允许的范围内
    /// </summary>
    private bool IsWithinStartDistance() {
        float distance = Vector3.Distance(transform.position, startPosition);
        return distance <= maxChaseDistance;
    }

    private void OnTriggerEnter(Collider other)
    {
  
        if (!other.CompareTag("Player")) return;
        if (!IsAlive || currentState == EnemyState.Die) return;

        // 保存当前大地图场景名
        string currentScene = SceneManager.GetActiveScene().name;
        BattleData.currentBattleFieldScene = currentScene;
        PlayerPrefs.SetString("LastScene", currentScene);

        BattleData.playerPosition = other.transform.position;
        BattleData.hasSavedPosition = true;

        BattleData.monsterId = fixedMonsterId;
        BattleData.triggerMonsterId = fixedMonsterId;
        BattleData.enemyData = data;

        // 随机生成 1-6 个敌人
        int enemyCount = Random.Range(1, 7);
        BattleData.enemyList = new List<EnemyData>();
        for (int i = 0; i < enemyCount; i++)
        {
            // 可以是相同类型，也可以根据权重随机不同类型
            BattleData.enemyList.Add(data); // 暂时都用同一种怪
        }

        BattleData.playerStats = FindObjectOfType<PlayerStatsContainer>()?.stats;
        SceneManager.LoadScene("Battle01Scene");
    }

    /// <summary>
    /// 更新动画
    /// </summary>
    protected override void UpdateAnimation()
    {
        if (anim == null) return;

        if (isWaiting)
        {
            anim.SetBool("IsWaiting", true);
            anim.SetBool("IsChasing", false);
        }
        else
        {
            anim.SetBool("IsWaiting", false);
            anim.SetBool("IsChasing", currentState == EnemyState.Chase);
        }
    }

    /// <summary>
    /// 怪物死亡，场景中消失
    /// </summary>
    public new void Die()
    {
        if (currentState == EnemyState.Die) return;
        currentState = EnemyState.Die;
        agent.isStopped = true;

        string currentScene = SceneManager.GetActiveScene().name;
        GameManager.Instance.KillMonster(BattleData.monsterId, currentScene);

        EnemyPool.Instance.ReturnToPool(gameObject);
    }
}
