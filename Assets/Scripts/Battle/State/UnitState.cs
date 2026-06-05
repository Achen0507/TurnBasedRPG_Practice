namespace Battle
{
    /// <summary>
    /// 单位状态（增益/减益）
    /// </summary>
    public enum UnitState
    {
        None,           // 无
        Poison,         // 中毒
        Sleep,          // 睡眠
        Seal,           // 封咒
        Berserk,        // 乱
        Protect,        // 保护（物理减伤）
        MagicShield,    // 护法（法术减伤）
        Haste,          // 加速
        Slow,            // 减速
        GongUp,  // 增攻
        FangUp, // 增防
        SuUp// 增速
    }
}