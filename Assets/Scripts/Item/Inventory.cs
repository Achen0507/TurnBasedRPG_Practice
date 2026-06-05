using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class InventorySlot
{
    public ItemData item;
    public int amount;

    public InventorySlot(ItemData item, int amout) {
        this.item = item;
        this.amount = amout;
    }
}
[System.Serializable]
public class EquipmentSlot
{
    public EquipmentData equip;
    public int amount;

    public EquipmentSlot(EquipmentData equip, int amount)
    {
        this.equip = equip;
        this.amount = amount;
    }
}

[System.Serializable]
public class SkillSlot
{
    public SkillData skill;
    public bool isLearned;

    public SkillSlot(SkillData skill, bool isLearned)
    {
        this.skill = skill;
        this.isLearned = isLearned;
    }
}

public class Inventory:MonoBehaviour
{
    public static Inventory Instance { get; private set;  }

    [Header("道具")]
    public List<InventorySlot> items = new List<InventorySlot>();

    [Header("装备")]
    public List<EquipmentSlot> equipments = new List<EquipmentSlot>();

    [Header("法术")]
    public List<SkillSlot> skills = new List<SkillSlot>();

    private void Awake()
    {
        if (Instance == null) {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else { Destroy(gameObject); }
    }

    // ========== 道具方法 ==========
    public void AddItem(ItemData item, int amount) {
        if (item == null || amount < 0) return;

        int originalAmount = amount;  

        var slot = items.Find(s => s.item == item && s.amount < item.maxStack);
        if (slot != null)
        {
            int canAdd = Mathf.Min(amount, item.maxStack - slot.amount);
            slot.amount += canAdd;
            amount -= canAdd;
        }

        while (amount > 0) {
            int add = Mathf.Min(amount, item.maxStack);
            items.Add(new InventorySlot(item, add));
            amount -= add;
        }

        OnInventoryChanged?.Invoke();
    }

    public bool RemoveItem(ItemData item, int amount) {
        int remaining = amount;
        for (int i = items.Count - 1; i >= 0 && remaining > 0; i--) {
            if (items[i].item == item) {
                if (items[i].amount <= remaining)
                {
                    remaining -= items[i].amount;
                    items.RemoveAt(i);
                }
                else {
                    items[i].amount -= remaining;
                    remaining = 0;
                }
            }
        }
        if (remaining == 0) {
            OnInventoryChanged?.Invoke();
            return true;
        }
        return false;
    }

    public int GetItemCount(ItemData item) {
        int total = 0;
        foreach (var slot in items) {
            if (slot.item == item) total += slot.amount;
        }return total;
    }

    public List<InventorySlot> GetItems() => items;

    // ========== 装备方法 ==========
    public void AddEquipment(EquipmentData equip, int amount = 1)
    {
        if (equip == null || amount <= 0) return;

        var slot = equipments.Find(s => s.equip == equip);
        if (slot != null)
        {
            slot.amount += amount;
        }
        else
        {
            equipments.Add(new EquipmentSlot(equip, amount));
        }

        OnInventoryChanged?.Invoke();
    }
    public bool RemoveEquipment(EquipmentData equip, int amount = 1)
    {
        var slot = equipments.Find(s => s.equip == equip);
        if (slot == null || slot.amount < amount) return false;

        slot.amount -= amount;
        if (slot.amount <= 0)
        {
            equipments.Remove(slot);
        }

        OnInventoryChanged?.Invoke();
        return true;
    }
    public int GetEquipmentCount(EquipmentData equip)
    {
        var slot = equipments.Find(s => s.equip == equip);
        return slot != null ? slot.amount : 0;
    }
    public List<EquipmentSlot> GetEquipmentsForCharacter(int characterIndex)
    {
        // 暂时返回所有装备（因为只有一个角色）
        return equipments;
    }

    public List<EquipmentSlot> GetEquipments() => equipments;

    // ========== 法术方法 ==========
    public void LearnSkill(SkillData skill)
    {
        if (skill == null) return;

        var slot = skills.Find(s => s.skill == skill);
        if (slot != null)
        {
            slot.isLearned = true;
        }
        else
        {
            skills.Add(new SkillSlot(skill, true));
        }

        OnInventoryChanged?.Invoke();
    }

    public bool HasSkill(SkillData skill)
    {
        var slot = skills.Find(s => s.skill == skill);
        return slot != null && slot.isLearned;
    }

    public List<ItemData> GetItemsByType(ItemType type) {
        List<ItemData> result = new List<ItemData>();
        foreach (var slot in items)
        {
            if (slot.item != null && slot.item.itemType == type)
                result.Add(slot.item);
        }
        return result;
    }

    public List<SkillSlot> GetSkills() => skills;

    public System.Action OnInventoryChanged;
}
