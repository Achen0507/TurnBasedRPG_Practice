namespace Battle
{
    /// <summary>
    /// 回合内阶段
    /// </summary>
    public enum TurnPhase
    {
        SelectCommand, 
        SelectTarget,
        ExecuteAction, // 执行动作
        CheckResult  
    }
}

