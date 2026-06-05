/// <summary>
/// 战斗状态枚举
/// </summary>
namespace Battle
{
    public enum BattleState
    {
        Start,
        PlayerTurn, 
        EnemyTurn,  
        WaitingInput,
        Executing, // 执行技能/攻击动画
        Victory,
        Defeat,
        Escape 
    }
}
