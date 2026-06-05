using UnityEngine;
using UnityEngine.UI;

public class CharacterPage : MonoBehaviour
{
    [Header("立绘")]
    public Image portraitImage;
    public Sprite defaultPortrait;  

    [Header("经验")]
    public Text totalExpText;      
    public Text requiredExpText;  
    public Text currentLevelText;

    private void Start()
    {
        var stats = GetCurrentStats();
        if (stats != null)
        {
            stats.OnLevelUp += Refresh;
            stats.OnExpChanged += Refresh;
        }
        Refresh();
    }
    private CharacterStats GetCurrentStats()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            var container = player.GetComponent<PlayerStatsContainer>();
            if (container != null)
            return container.stats;
        }
        return null;
    }
    private void OnEnable()
    {
        Refresh();
    }

    public void Refresh() {

        var stats = GetCurrentStats();
        if (stats == null) return;

        int requiredForNextLevel = stats.GetRequiredExp() - stats.currentExp;
        if (requiredForNextLevel < 0) requiredForNextLevel = 0;

        if (portraitImage != null && defaultPortrait != null)
            portraitImage.sprite = defaultPortrait;

        totalExpText.rectTransform.anchoredPosition = new Vector2(0,10);
        totalExpText.rectTransform.sizeDelta = new Vector2(280, 50);
        totalExpText.text = $"总经验：{stats.totalExp}";
        totalExpText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        totalExpText.color = Color.black;
        totalExpText.fontSize = 40;

        requiredExpText.rectTransform.anchoredPosition = new Vector2(0, 10);
        requiredExpText.rectTransform.sizeDelta = new Vector2(280, 50);
        requiredExpText.text = $"所需经验：{requiredForNextLevel}";
        requiredExpText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        requiredExpText.color = Color.black;
        requiredExpText.fontSize = 40;

        currentLevelText.rectTransform.anchoredPosition = new Vector2(0, 0);
        currentLevelText.text = $"等级：{stats.CurrentLevel}";
        currentLevelText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        currentLevelText.color = Color.black;
        currentLevelText.fontSize = 40;
    }
}
