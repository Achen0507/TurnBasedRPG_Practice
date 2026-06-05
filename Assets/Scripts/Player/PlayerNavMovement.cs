using UnityEngine;
using UnityEngine.AI;

public class PlayerNavMovement : MonoBehaviour
{
    [Header("NAV设置")]
    public float stoppingDistance = 0.02f;

    private NavMeshAgent agent;
    private bool isMoving = false;
    private Vector3 targetPos;
    private bool isEnabled = true;
    private Animator anim;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        if (agent == null)
        {
            agent = gameObject.AddComponent<NavMeshAgent>();
        }
        agent.acceleration = 100f;
        agent.speed = 3.5f;
        agent.angularSpeed = 1000f;
        agent.stoppingDistance = stoppingDistance;

        anim = GetComponent<Animator>();

    }

    private void Update()
    {
        if (isMoving && !agent.pathPending)
        {
            if (agent.remainingDistance <= agent.stoppingDistance)
            {
                StopMoving();
            }
        }
        // 动画：根据是否移动来播放 Walk
        if (anim != null)
        {
            bool isWalking = isMoving && agent.remainingDistance > agent.stoppingDistance;
            anim.SetBool("IsWalking", isWalking);
        }
    }

    /// <summary>
    /// 移动到指定位置
    /// </summary>
    public void MoveToPosition(Vector3 worldPosition)
    {
        if (!isEnabled) return;
        if (agent == null) return;

        if (!agent.isOnNavMesh) ForceUpdatePosition();
        if (!agent.isOnNavMesh)
        {
            return;
        }

        targetPos = worldPosition;
        agent.SetDestination(targetPos);
        isMoving = true;

        OnStartMoving?.Invoke();
    }

    /// <summary>
    /// 停止移动
    /// </summary>
    public void StopMoving()
    {
        if (agent == null) return;
        try
        {
            if (agent.isOnNavMesh && agent.isActiveAndEnabled)
            {
                agent.ResetPath();
            }
        }
        catch (System.Exception e)
        {
            Debug.LogWarning($"ResetPath 失败: {e.Message}");
        }

        isMoving = false;
        OnStopMoving?.Invoke();
    }

    /// <summary>
    /// 是否正在移动
    /// </summary>
    public bool IsMoving()
    {
        return isMoving && agent.remainingDistance > agent.stoppingDistance;
    }

    /// <summary>
    /// 获取当前目标位置
    /// </summary>
    public Vector3 GetTargetPosition()
    {
        return targetPos;
    }

    public void SetActive(bool enabled)
    {
        isEnabled = enabled;
        if (!enabled)
        {
            StopMoving();
            if (anim != null) anim.SetBool("IsWalking", false);
            if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh) agent.enabled = false;
        }
        else
        {
            if (agent != null) agent.enabled = true;
        }
    }

    /// <summary>
    /// 强制更新位置
    /// </summary>
    public void ForceUpdatePosition()
    {
        if (agent == null) return;
        agent.enabled = true;
        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 5f, NavMesh.AllAreas))
        {
            transform.position = hit.position;
            agent.Warp(hit.position);
        }
        else { Debug.LogError("附近没有 NavMesh！"); }
    }

    public System.Action OnStartMoving;
    public System.Action OnStopMoving;
}