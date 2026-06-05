using UnityEngine;
using UnityEngine.UI;
using static ShopUI;

public class ShopItemSlot : MonoBehaviour
{
    public Text nameText;
    public Text priceText;
    public Text itemDescText;
    public Text amountText;         
    public QuantitySelector quantitySelector;
    public Button itemButton;       
    public Image highlight;

    private BaseItemData item;
    private int price;
    private int maxAmount = 99;
    private System.Action<ShopItemSlot> onSelect;

    public void Init(BaseItemData data, int itemPrice, System.Action<ShopItemSlot> selectCallback, int stock = 0,bool buyMode =true) {
        item = data;
        price = itemPrice;
        onSelect = selectCallback;
        maxAmount = stock > 0 ? stock : 99;

        if (nameText != null) nameText.text = data.itemName;
        if (priceText != null) priceText.text = $"{price} ";

        if(amountText!=null)
        {
            if (stock > 0)
                amountText.text = $"x{stock}";
            else
                amountText.gameObject.SetActive(false);
        }

        if (quantitySelector != null) {
            quantitySelector.Init(OnAmountChanged, maxAmount);
        }

        if (itemButton != null)
            itemButton.onClick.AddListener(() => {
                onSelect?.Invoke(this);
            });
    }

    private void OnAmountChanged(int amount) {
        if (priceText != null) {
            int total = price * amount;
            priceText.text = $"{total} ";
        }
    }
    public void SetSoldOut()
    {
        if (itemButton != null)
            itemButton.interactable = false;

        if (priceText != null)
            priceText.text = "ÊÛóÀ";

        if (quantitySelector != null)
            quantitySelector.gameObject.SetActive(false);
    }

    private ShopItemConfig shopConfig;

    public void SetShopConfig(ShopItemConfig config)
    {
        shopConfig = config;
    }

    public ShopItemConfig GetShopConfig() => shopConfig;

    public void SetHighlight(bool isSelected)
    {
        if (highlight != null) highlight.gameObject.SetActive(isSelected);
    }

    public BaseItemData GetItem() => item;
    public int GetPrice() => price;
    public int GetSelectedAmount() => quantitySelector != null ? quantitySelector.GetAmount() : 1;
}
