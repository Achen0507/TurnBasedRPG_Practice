using UnityEngine;

public class LevelCalculator {
    [Header("经验曲线配置")]
    [SerializeField] private int baseExp = 30;
    [SerializeField] private float exponent = 0.5f;
    [SerializeField] private int maxLevel = 99;

    /// <summary>
    /// 计算升到指定等级所需的总经验
    /// 公式：exp = base * level^exponent
    /// </summary>
    public int GetExpForLevel(int level) {
        if (level <= 1) return 0;
        if (level > maxLevel) level = maxLevel;

        //公式
        return Mathf.FloorToInt(baseExp * Mathf.Pow(level - 1, exponent));
    }

    /// <summary>
    /// 从当前等级和经验值，计算出新的等级
    /// </summary>
    public int CalculateLevel(int currentExp) {
        int level = 1;
        while (level < maxLevel && currentExp >= GetExpForLevel(level + 1)) { level++; }
        return level;
    }

    /// <summary>
    /// 获取当前等级升到下一级还需要多少经验
    /// </summary>
    public int ExpToNextLevel(int currentLevel, int currentExp) {
        int requiredForNext = GetExpForLevel(currentLevel + 1);
        return Mathf.Max(0, requiredForNext - currentLevel);
    }
}
