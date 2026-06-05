using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopUI : MonoBehaviour
{
    public static ShopUI Instance { get; private set; }

    [Header("面板")]
    public GameObject shopPanel;

    [Header("商品列表")]
    public Transform itemListContainer;  
    public GameObject shopItemPrefab;    

    [Header("切换按钮")]
    public Button buyButton;
    public Button sellButton;
    public Button leaveButton;

    [Header("玩家信息")]
    public Text goldText;
    public Text currentGoldText;

    private List<ShopItemSlot> shopSlots = new List<ShopItemSlot>();
    private ShopItemConfig selectedConfig;

    [System.Serializable]
    public class ShopItemConfig
    {
        public BaseItemData item;   // 物品/装备
        public int stock = 1;       // 商店库存（-1 表示无限）
    }

    [Header("商品列表")]
    public List<ShopItemConfig> shopItems = new List<ShopItemConfig>();

    private bool isBuyMode = true;
    private int currentTransactionGold = 0;

    private BaseItemData selectedItem;
    private int selectedPrice;
    private ShopItemSlot selectedSlot;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    { 
        if (buyButton != null)
            buyButton.onClick.AddListener(OnBuyButtonClick);
        if (sellButton != null)
            sellButton.onClick.AddListener(OnSellButtonClick);
        if (leaveButton != null)
            leaveButton.onClick.AddListener(OnLeaveButtonClick);
    }

    public void SetShopItems(List<ShopItemConfig> items)
    {
        shopItems = items;
        if (shopPanel.activeSelf)
        {
            RefreshList();
        }
    }

    public void OpenShop() {
        shopPanel.SetActive(true);
        currentTransactionGold = 0;
        UpdateGoldDisplay();
        SwitchMode(true);
    }

    public void CloseShop() {
        shopPanel.SetActive(false);
        UIManager.Instance.EnablePlayerMovement();

        var stats = GetPlayerStats();
        if (stats != null && currentTransactionGold != 0) {
            stats.gold += currentTransactionGold;
            currentTransactionGold = 0;
        }
    }

    private void SwitchMode(bool isBuy) {
        isBuyMode = isBuy;

        selectedItem = null;
        selectedSlot = null;
        RefreshList();
    }

    private void RefreshList()
    {
        foreach (var slot in shopSlots)
            Destroy(slot.gameObject);
        shopSlots.Clear();

        if (isBuyMode)
        {
            foreach (var config in shopItems)
            {
                if (config.item == null) continue;

                int price = GetItemPrice(config.item);
                var slotObj = Instantiate(shopItemPrefab, itemListContainer);
                var slot = slotObj.GetComponent<ShopItemSlot>();

                int maxAmount = config.stock;
                slot.Init(config.item, price,OnSelectItem, maxAmount, true);
                slot.SetShopConfig(config);

                if (config.stock <= 0) { slot.SetSoldOut(); }
                shopSlots.Add(slot);
            }
        }
        else
        {
            var inventoryItems = Inventory.Instance.GetItems();
            foreach (var slot in inventoryItems)
            {
                int price = GetSellPrice(slot.item);
                var slotObj = Instantiate(shopItemPrefab, itemListContainer);
                var slotUI = slotObj.GetComponent<ShopItemSlot>();
                slotUI.Init(slot.item, price, OnSelectItem, slot.amount, false);
                shopSlots.Add(slotUI);
            }
        }

        foreach (var slot in shopSlots)
            slot.SetHighlight(false);
    }
    private void OnSelectItem(ShopItemSlot slot)
    {
        selectedSlot = slot;
        selectedItem = slot.GetItem();
        selectedPrice = slot.GetPrice();
        selectedConfig = slot.GetShopConfig();

        foreach (var s in shopSlots)
            s.SetHighlight(s == selectedSlot);
    }

    private int GetItemPrice(BaseItemData item)
    {
        if (item is EquipmentData equip)
            return equip.buyPrice;
        if (item is ItemData itemData)
            return itemData.buyPrice;
        return 0;
    }
    private int GetSellPrice(BaseItemData item)
    {
        if (item is EquipmentData equip)
            return equip.sellPrice;
        if (item is ItemData itemData)
            return itemData.sellPrice ;
        return 0;
    }

    private void OnBuyItem(ShopItemConfig config, int amount)
    {
        if (config.stock < amount) {
            return;
        }

        var stats = GetPlayerStats();
        if (stats == null) return;

        int price = GetItemPrice(config.item);
        int totalPrice = price * amount;
        int availableGold = stats.gold + currentTransactionGold;

        if (availableGold >= totalPrice)
        {
            currentTransactionGold -= totalPrice;
            config.stock -= amount;

            // 根据类型添加物品
            if (config.item is ItemData itemData)
                Inventory.Instance.AddItem(itemData, amount);
            else if (config.item is EquipmentData equipData)
                Inventory.Instance.AddEquipment(equipData, amount);

            UpdateGoldDisplay();
            RefreshList();
        }
        else
        {
            Debug.Log("金币不足");
        }
    }

    private void OnSellItem(BaseItemData item, int price, int amount) {
        int totalPrice = price * amount;
        int currentCount = GetItemCount(item);

        if (currentCount >= amount)
        {
            currentTransactionGold += totalPrice;

            if (item is ItemData itemData)
                Inventory.Instance.RemoveItem(itemData, amount);
            else if (item is EquipmentData equipData)
                Inventory.Instance.RemoveEquipment(equipData, amount);

            UpdateGoldDisplay();
            RefreshList();
        }
        else
        {
            Debug.Log($"物品不足，只有 {currentCount} 个");
        }
    }

    private int GetItemCount(BaseItemData item)
    {
        if (item is ItemData itemData)
            return Inventory.Instance.GetItemCount(itemData);
        if (item is EquipmentData equipData)
            return Inventory.Instance.GetEquipmentCount(equipData);
        return 0;
    }

    private void UpdateGoldDisplay()
    {
        var stats = GetPlayerStats();
        if (stats == null) return;

        int availableGold = stats.gold + currentTransactionGold;

        if (goldText != null) goldText.text = $"共有：{availableGold} ";

        if (currentGoldText != null)
        {
            if (currentTransactionGold >= 0)
                currentGoldText.text = $"累计：{currentTransactionGold}";
            else
                currentGoldText.text = $"累计：{currentTransactionGold}";

        }
    }

    private CharacterStats GetPlayerStats() {
        var player = GameObject.FindGameObjectWithTag("Player");
        var container = player?.GetComponent<PlayerStatsContainer>();
        return container?.stats;
    }

    public void OnBuyButtonClick()
    {
        // 确保在购买模式
        if (!isBuyMode)
        {
            SwitchMode(true);  // 切换到购买模式
            return;
        }

        // 执行购买
        if (selectedItem == null)
        {
            Debug.Log("请先选择商品");
            return;
        }
        int amount = selectedSlot != null ? selectedSlot.GetSelectedAmount() : 1;
        OnBuyItem(selectedConfig, amount);
    }

    // 底部出售按钮点击
    public void OnSellButtonClick()
    {
        // 确保在出售模式
        if (isBuyMode)
        {
            SwitchMode(false);  // 切换到出售模式
            return;
        }
        // 执行出售
        if (selectedItem == null)
        {
            Debug.Log("请先选择物品");
            return;
        }
        int amount = selectedSlot != null ? selectedSlot.GetSelectedAmount() : 1;
        OnSellItem(selectedItem, selectedPrice, amount);
    }

    // 底部离开按钮点击
    public void OnLeaveButtonClick()
    {
        CloseShop();
    }
}