using System;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlotUI : MonoBehaviour
{
    public Text nameText;
    public Text countText;
    public Image highlight;
    public Button button;

    public BaseItemData itemData;
    private Action<BaseItemData> OnSelect;
    private Action<BaseItemData> OnUse;

    private float lastClickTime = 0f;
    private float doubleClickInterval = 0.5f;

    public void Init(BaseItemData data, int count, Action<BaseItemData> selectCallback, Action<BaseItemData> useCallback)
    {
        itemData = data;
        OnSelect = selectCallback;
        OnUse = useCallback;

        if (nameText != null) nameText.text = data.itemName;
        if (countText != null) countText.text = $"x{count}";
        if (button != null) button.onClick.AddListener(OnClick);

        SetHighlight(false);
    }

    private void OnClick()
    {
        float timeSinceLastClick = Time.time - lastClickTime;
        lastClickTime = Time.time;

        if (timeSinceLastClick <= doubleClickInterval)
        {
            OnUse?.Invoke(itemData);
        }
        else
        {
            OnSelect?.Invoke(itemData);
        }
    }

    public void SetHighlight(bool isSelected)
    {
        if (highlight != null) highlight.gameObject.SetActive(isSelected);
    }
}
