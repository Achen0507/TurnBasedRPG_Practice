using UnityEngine;

[CreateAssetMenu(fileName = "CharacterData", menuName = "Character/CharacterData")]
public class CharacterData : ScriptableObject
{
    [Header("基本信息")]
    public string characterName;
    public Sprite portrait; //行动条头像
    public SkillData initialSkill;  //初始法术

    [Header("战斗属性")]
    public int baseMaxHp = 45;
    public int baseMaxMp = 30;
    public int baseMaxQiLi = 30;
    public int baseAttack = 20;
    public int baseDefense = 10;
    public float baseSpeed = 4f;
    public float baseYun = 5f;
    public int baseExp = 30;

    [Header("成长系数")]
    public float hpGrowthPerLevel = 15f;
    public float mpGrowthPerLevel = 10f;
    public float qiliGrowthPerLevel = 8f;
    public float attackGrowthPerLevel = 3f;
    public float defenseGrowthPerLevel = 2f;
    public float speedGrowthPerLevel = 0.3f;
    public float expGrowthPerLevel = 30f;
}
