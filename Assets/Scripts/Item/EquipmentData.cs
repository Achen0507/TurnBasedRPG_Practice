using UnityEngine;


[CreateAssetMenu(fileName = "EquipmentData", menuName = "Equip/EquipmentData")]
public class EquipmentData : BaseItemData
{
    [Header("装备属性")]
    public EquipmentType equipmentType; 
    public int maxStack = 99;   
    public int sellPrice = 10;
    public int buyPrice = 20;


    public int attackBonus = 0;
    public int defenseBonus = 0;
    public int hpBonus = 0;
    public int mpBonus = 0;
    public float speedBonus = 0;
    public float yunBonus = 0;

    // 特殊加成
    public int hpRegenBonus = 0;
    public int mpRegenBonus = 0;
    public float expBonus = 0;
}

public enum EquipmentType
{
    None,
    Weapon,     // 武器
    Armor,      // 护具
    Head,       // 头饰
    Shoes,      // 鞋子
    Accessory   // 饰品
}

