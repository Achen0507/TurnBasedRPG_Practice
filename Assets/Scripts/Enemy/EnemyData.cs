using UnityEngine;

[CreateAssetMenu(fileName ="NewEnemy",menuName ="Enemy/EmenyData")]
public class EnemyData : ScriptableObject
{
    [Header("基础信息")]
    public string enemyName;
    public Enemy.EnemyType enemyType;
    public string enemyTypeID;
    public Sprite portrait;  

    [Header("战斗属性")]
    public int maxHp = 35; 
    public int attack = 8;
    public int defense = 5;
    public float speed = 8f;  //速
    public float yunSpeed = 5f; //运

    public SkillData[] skills;

    public float walkSpeed = 2f;   // 巡逻速度
    public float chaseSpeed = 5f;  // 追击速度



    [Header("追击范围")]
    public float chaseRange = 10f;  // 多远开始追击


     [Header("Boss 设置（仅 Boss 怪）")]
    public bool isBoss;

    [Header("奖励")]
    public int expReward =3;
    public int goldReward =100;

    [Header("掉落")]
    public ItemData dropItem;           // 掉落的物品
    public int dropAmountMin = 1;       // 最少掉落数量
    public int dropAmountMax = 3;       // 最多掉落数量
    public float dropRate = 0.5f;       // 掉落概率（0.5 = 50%）

    public GameObject enemyPrefab;
}
