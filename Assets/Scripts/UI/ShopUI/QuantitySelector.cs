using UnityEngine;
using UnityEngine.UI;

public class QuantitySelector : MonoBehaviour
{
    public Text amountText;
    public Button decreaseButton; 
    public Button increaseButton;

    private int currentAmount = 1;
    private int minAmount = 1;
    private int maxAmount = 99;
    private System.Action<int> onAmountChanged;

    private void Start()
    {
        if (decreaseButton != null)
            decreaseButton.onClick.AddListener(Decrease);
        if (increaseButton != null)
            increaseButton.onClick.AddListener(Increase);

        UpdateDisplay();
    }

    public void Init(System.Action<int> callback, int max = 99) {
        onAmountChanged = callback;
        maxAmount = max;
        currentAmount = 1;
        UpdateDisplay();
    }
    public int GetAmount() {
        return currentAmount;
    }

    private void Increase() {
        if (currentAmount < maxAmount)
        {
            currentAmount++;
            UpdateDisplay();
            onAmountChanged?.Invoke(currentAmount);
        }
    }

    private void Decrease()
    {
        if (currentAmount > minAmount)
        {
            currentAmount--;
            UpdateDisplay();
            onAmountChanged?.Invoke(currentAmount);
        }
    }

    private void UpdateDisplay()
    {
        if (amountText != null)
            amountText.text = currentAmount.ToString();
    }
}
