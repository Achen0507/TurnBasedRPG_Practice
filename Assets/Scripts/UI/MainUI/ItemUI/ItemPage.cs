using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemPage : MonoBehaviour
{
    public Transform itemListContainer;
    public GameObject itemSlotPrefab;
    public Text detailDesc;

    [Header("分类 Tab")]
    public Button consumTab;      // 消耗品
    public Button migongTab;      // 迷宫道具
    public Button battleTab;      // 战斗道具
    public Button specialTab;     // 特殊道具
    public Button storyTab;       // 剧情道具
    public Button skillBookTab;   // 法术书

    private List<ItemSlotUI> itemSlots = new List<ItemSlotUI>();
    private ItemData selectedItem;
    private ItemType currentFilter = ItemType.Consumable; 
    private void Start()
    {
        if (consumTab != null) consumTab.onClick.AddListener(() => SetFilter(ItemType.Consumable));
        if (migongTab != null) migongTab.onClick.AddListener(() => SetFilter(ItemType.MigongItem));
        if (battleTab != null) battleTab.onClick.AddListener(() => SetFilter(ItemType.BattleItem));
        if (specialTab != null) specialTab.onClick.AddListener(() => SetFilter(ItemType.SpecialItem));
        if (storyTab != null) storyTab.onClick.AddListener(() => SetFilter(ItemType.StoryItem));
        if (skillBookTab != null) skillBookTab.onClick.AddListener(() => SetFilter(ItemType.SkillBook));
    }

    private void SetFilter(ItemType type) {
        currentFilter = type;
        Refresh();
    }
    public void Refresh()
    {
        foreach (var slot in itemSlots)
            Destroy(slot.gameObject);
        itemSlots.Clear();

        var items = Inventory.Instance.GetItems();
        foreach (var slot in items)
        {
            if (slot.item.itemType != currentFilter)
                continue;

            var slotObj = Instantiate(itemSlotPrefab, itemListContainer);
            var slotUI = slotObj.GetComponent<ItemSlotUI>();

            slotUI.Init(slot.item, slot.amount, OnItemSelected, OnItemUsed);
            itemSlots.Add(slotUI);
        }
        if (detailDesc != null) detailDesc.text = "";
    }

    private void OnItemSelected(BaseItemData data)
    {
        ItemData item = data as ItemData;
        if (item == null) return;
        selectedItem = item;
        if (detailDesc != null) detailDesc.text = item.description;

        foreach (var slot in itemSlots)
            slot.SetHighlight(slot.itemData == data);
    }

    private void OnItemUsed(BaseItemData data)
    {
        ItemData item = data as ItemData;
        if (item == null) return;

        var player = GameObject.FindGameObjectWithTag("Player");
        var container = player?.GetComponent<PlayerStatsContainer>();
        var stats = container?.stats;
        if (stats == null) return;

        if (item.effect != null)
        {
            switch (item.effect.effectType)
            {
                case EffectType.Heal:
                    int newHp = Mathf.Min(stats.GetMaxHp(), stats.CurrentHp + item.effect.value);
                    stats.CurrentHp = newHp;
                    break;
                case EffectType.Mana:
                    int newMp = Mathf.Min(stats.GetMaxMp(), stats.CurrentMp + item.effect.value);
                    stats.CurrentMp = newMp;
                    break;
                case EffectType.Revive:
                    if (stats.CurrentHp <= 0)
                        stats.Revive(item.effect.value);
                    else
                    {
                        int newReviveHp = Mathf.Min(stats.GetMaxHp(), stats.CurrentHp + item.effect.value);
                        stats.CurrentHp = newReviveHp;
                    }
                    break;
            }
        }

        Inventory.Instance.RemoveItem(item, 1);
        Refresh();

        if (selectedItem != null && Inventory.Instance.GetItemCount(selectedItem) == 0)
        {
            selectedItem = null;
            if (detailDesc != null) detailDesc.text = "";
        }
    }
}
