using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SkillData", menuName = "Skill/SkillData")]
public class SkillData : BaseItemData
{
    [Header("法术属性")]
    public SkillType skillType;
    public int mpCost;
    public int baseDamage;
    public SkillTarget target;  //单体、全体、自己
    public List<SkillUnlock> unlocks;  // 使用次数达标后解锁的新技能

    [Header("读条")]
    public float baseCastTime =6f;
    public float caseTimePerLevel =1f;

    [Header("特效")]
    public GameObject effectPrefab;

    [Header("升级所需使用次数")]
    public int[] upgradeUses = { 0, 15, 25, 45 }; 
}

public enum SkillType {
    Wind, Thunder, Water, Fire, Earth,Qili
}

public enum SkillTarget
{
    Self, SingleEnemy, AllEnemies, SingleAlly, AllAllies
}

[System.Serializable]
public class SkillUnlock
{
    public int requiredUses;   // 需要多少使用次数
    public SkillData newSkill;  // 解锁的技能
}

