using UnityEngine;
using UnityEngine.UI;

public class ShopDialogUI : MonoBehaviour
{
    public Button talkButton;
    public Button shopButton;
    public Button exitButton;

    private System.Action onTalk;
    private System.Action onShop;
    private System.Action onExit;

    private void Start()
    {
        if (talkButton != null) talkButton.onClick.AddListener(() => onTalk?.Invoke());
        if (shopButton != null) shopButton.onClick.AddListener(() => onShop?.Invoke());
        if (exitButton != null) exitButton.onClick.AddListener(() => onExit?.Invoke());
    }
    public void SetCallbacks(System.Action talk, System.Action shop, System.Action exit)
    {
        onTalk = talk;
        onShop = shop;
        onExit = exit;
    }
}
