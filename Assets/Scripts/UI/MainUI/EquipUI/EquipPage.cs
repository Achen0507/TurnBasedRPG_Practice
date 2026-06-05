using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EquipPage : MonoBehaviour
{
    public Transform equipListContainer;
    public GameObject itemSlotPrefab;

    [Header("详情")]
    public Text equipNameText;
    public Text equipDescText;

    [Header("装备槽")]
    public Text weaponText;      // 武器槽
    public Text headText;        // 头饰槽
    public Text armorText;       // 护具槽
    public Text shoesText;       // 鞋子槽
    public Text accessory1Text;  // 饰品1
    public Text accessory2Text;  // 饰品2

    [Header("属性加成")]
    public Text bonusAttackText;   // 攻击加成
    public Text bonusDefenseText;  // 防御加成
    public Text bonusSpeedText;    // 速度加成
    public Text bonusYunText;   // 运气加成（以后用）

    [Header("分类 Tab")]
    public Button weaponTab;
    public Button headTab;
    public Button armorTab;
    public Button shoesTab;
    public Button accessoryTab;

    private List<ItemSlotUI> equipSlots = new List<ItemSlotUI>();
    private CharacterStats stats;
    private EquipmentData selectedEquip;
    private EquipmentType currentFilter = EquipmentType.Weapon;  

    private void Start()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        var container = player?.GetComponent<PlayerStatsContainer>();
        stats = container?.stats;

        if (weaponTab != null) weaponTab.onClick.AddListener(() => SetFilter(EquipmentType.Weapon));
        if (headTab != null) headTab.onClick.AddListener(() => SetFilter(EquipmentType.Head));
        if (armorTab != null) armorTab.onClick.AddListener(() => SetFilter(EquipmentType.Armor));
        if (shoesTab != null) shoesTab.onClick.AddListener(() => SetFilter(EquipmentType.Shoes));
        if (accessoryTab != null) accessoryTab.onClick.AddListener(() => SetFilter(EquipmentType.Accessory));
    }
    private void SetFilter(EquipmentType type)
    {
        currentFilter = type;
        Refresh(0);
    }
    private CharacterStats GetStatsForCharacter(int characterIndex)
    {
        // 暂时只有一个角色
        var player = GameObject.FindGameObjectWithTag("Player");
        var container = player?.GetComponent<PlayerStatsContainer>();
        return container?.stats;
    }
    private void RefreshBonusStats()
    {
        int totalAttack = 0;
        int totalDefense = 0;
        float totalSpeed = 0;
        float totalYun = 0;

        foreach (var equip in stats.equippedItems)
        {
            if (equip == null) continue;
            totalAttack += equip.attackBonus;
            totalDefense += equip.defenseBonus;
            totalSpeed += equip.speedBonus;
            totalYun += equip.yunBonus;
        }

        if (bonusAttackText != null) bonusAttackText.text = $"({totalAttack})";
        if (bonusDefenseText != null) bonusDefenseText.text = $"({totalDefense})";
        if (bonusSpeedText != null) bonusSpeedText.text = $"({totalSpeed})";
        if (bonusYunText != null) bonusYunText.text = $"({totalYun})";
    }

    private void RefreshEquipmentSlots()
    {
        weaponText.text = "";
        headText.text = "";
        armorText.text = "";
        shoesText.text = "";
        accessory1Text.text = "";
        accessory2Text.text = "";

        foreach (var equip in stats.equippedItems)
        {
            if (equip == null) continue;

            switch (equip.equipmentType)
            {
                case EquipmentType.Weapon:
                    weaponText.text = equip.itemName;
                    break;
                case EquipmentType.Head:
                    headText.text = equip.itemName;
                    break;
                case EquipmentType.Armor:
                    armorText.text = equip.itemName;
                    break;
                case EquipmentType.Shoes:
                    shoesText.text = equip.itemName;
                    break;
                case EquipmentType.Accessory:
                    if (accessory1Text.text == "")
                        accessory1Text.text = equip.itemName;
                    else if (accessory2Text.text == "")
                        accessory2Text.text = equip.itemName;
                    break;
            }
        }
    }
    public void Refresh(int characterIndex)
    {
        stats = GetStatsForCharacter(characterIndex);
        if (stats == null) return;

        foreach (var slot in equipSlots)
            Destroy(slot.gameObject);
        equipSlots.Clear();

        var equipments = Inventory.Instance.GetEquipmentsForCharacter(characterIndex);  
        foreach (var slot in equipments)
        {
            if (slot.equip.equipmentType != currentFilter)
                continue;

            var slotObj = Instantiate(itemSlotPrefab, equipListContainer);
            var slotUI = slotObj.GetComponent<ItemSlotUI>();

            slotUI.Init(slot.equip, slot.amount, OnEquipSelected, null);
            equipSlots.Add(slotUI);
        }

        if (equipNameText != null) equipNameText.text = "";
        if (equipDescText != null) equipDescText.text = "";

        RefreshEquipmentSlots();
        RefreshBonusStats();
    }
    private void OnEquipSelected(BaseItemData data)
    {
        EquipmentData equip = data as EquipmentData;
        if (equip == null) return;
        if (stats == null) return;

        selectedEquip = equip;

        if (equipNameText != null) equipNameText.text = equip.itemName;
        if (equipDescText != null) equipDescText.text = equip.description;
        if (bonusAttackText != null) bonusAttackText.text = $"({equip.attackBonus})";
        if (bonusDefenseText != null) bonusDefenseText.text = $"({equip.defenseBonus})";
        if (bonusSpeedText != null) bonusSpeedText.text = $"({equip.speedBonus})";
        if (bonusYunText != null) bonusYunText.text = $"({equip.yunBonus})";

        EquipCurrentItem();
    }

    private void EquipCurrentItem()
    {
        if (selectedEquip == null || stats == null) return;

        if (selectedEquip.equipmentType == EquipmentType.Accessory)
        {
            var accessories = stats.equippedItems.FindAll(i => i != null && i.equipmentType == EquipmentType.Accessory);
            if (accessories.Count >= 2)
            {
                if (equipDescText != null) equipDescText.text = "饰品栏已满，无法装备";
                return;
            }
            stats.EquipItem(selectedEquip);
            Inventory.Instance.RemoveEquipment(selectedEquip, 1);
        }
        else
        {
            var existing = stats.equippedItems.Find(i => i != null && i.equipmentType == selectedEquip.equipmentType);
            if (existing != null)
            {
                stats.UnequipItem(existing);
                Inventory.Instance.AddEquipment(existing, 1);
            }
            stats.EquipItem(selectedEquip);
            Inventory.Instance.RemoveEquipment(selectedEquip, 1);
        }

        string equipName = selectedEquip.itemName;
        Refresh(0);

        selectedEquip = null;
    }
} 