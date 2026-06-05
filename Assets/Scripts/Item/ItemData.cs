using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "Item/ItemData")]
public class ItemData : BaseItemData
{
    [Header("道具属性")]
    public ItemType itemType;
    public ItemEffect effect;
    public int maxStack = 99;
    public int sellPrice = 10;
    public int buyPrice = 20;

    public GameObject effectPrefab;
}

public enum ItemType {
    Consumable,     // 消耗品（药品、食物等）
    MigongItem,
    BattleItem,
    SpecialItem,    
    StoryItem,
    SkillBook
}

[System.Serializable]
public class ItemEffect
{
    public EffectType effectType;  // 效果类型
    public int value;              // 效果数值
    public int target;             // 0=自己, 1=单体敌人, 2=全体
}

public enum EffectType {
    Heal,    
    Mana,    
    Revive,  // 复活

    // ===== 增益（对自己/友方）=====
    BuffAttack,     
    BuffDefense,    
    BuffSpeed,      
    BuffAll,       

     // ===== 负面（对敌方）=====
    DebuffAttack,  
    DebuffDefense,  
    DebuffSpeed,    

    // ===== 异常状态 =====
    Poison,         
    Paralysis,      // 麻痹（无法行动）
    Seal,           // 封印（无法使用法术）

    // 伤害类
    Damage,     
}