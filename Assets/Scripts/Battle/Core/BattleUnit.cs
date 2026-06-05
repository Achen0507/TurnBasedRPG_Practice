using UnityEngine;

public abstract class BattleUnit : MonoBehaviour
{
    //ATB 属性
    public float speed { get; protected set; } = 5f;           // 避免卡死占位
    public float yun { get; protected set; } = 3f;
    public float maxActionTime = 100f;  // 行动条最大值（100 表示满）

    public Sprite portrait { get; set; }

    public bool IsAlive { get; protected set; } = true;
    public bool IsCasting { get; set; } = false;

    private float currentActionTime;

    public float ActionProgress => currentActionTime / maxActionTime;

    protected virtual void Start()
    {
        // 错开初始行动条位置，避免所有人同时行动

        currentActionTime = Random.Range(0f, maxActionTime);

    }

    /// <summary>
    /// 每帧调用，更新行动条（由 BattleManager 驱动）
    /// </summary>
    //public void UpdateActionBar(float deltaTime)
    //{
    //    // 死亡或正在行动时，不积累行动条
    //    if (!IsAlive || isActing) return;
    //
    //    if (IsCasting)
    //    {
    //        //施法
    //        CastProgress += yun * deltaTime;
    //        if (CastProgress >= 1f)
    //        {
    //            IsCasting = false;
    //            CastProgress = 0f;
    //            OnCastComplete();
    //        }
    //    }
    //    else
    //    {
    //        currentActionTime += speed * deltaTime;
    //        if (currentActionTime >= maxActionTime)
    //        {
    //            currentActionTime = 0f;
    //            isActing = true;
    //            OnActionReady();
    //        }
    //    }
    //}

    /// <summary>
    /// 行动条满时调用，子类实现具体行为（玩家等待指令 / 敌人自动攻击）
    /// </summary>
    protected abstract void OnActionReady();

    protected virtual void OnCastComplete()
    {
        // 子类实现：释放法术
    }

    /// <summary>
    /// 死亡时调用，停止行动
    /// </summary>
    protected virtual void Die()
    {
        IsAlive = false;
    }
    public void SetSpeed(float newspeed) {
        speed = newspeed; 
    }

    public void SetYun(float newyun)
    {
        yun = newyun;
    }
    public void SetPortrait(Sprite newPortrait)
    {
        portrait = newPortrait;
    }
}
