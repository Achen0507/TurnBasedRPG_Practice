using UnityEngine;
using UnityEngine.UI;

public class PlayerStatusBar : MonoBehaviour
{
    public Slider hpSlider;
    public Slider mpSlider;
    public Slider qiLiSlider;
    public Text hpText;
    public Text mpText;
    public Text qiLiText;
    public Image portraitImage;
    public Text playerNameText;

    void Start()
    {
        var stats = PlayerStatsContainer.Instance?.stats;
        if (stats != null)
        {
            stats.OnHpChanged += RefreshUI;
            stats.OnMpChanged += RefreshUI;
            stats.OnQiLiChanged += RefreshUI;
        }
        RefreshUI();
    }
    void RefreshUI()
    {
        CharacterStats stats = null;

        PlayerStatsContainer container = FindObjectOfType<PlayerStatsContainer>();
        if (container != null && container.stats != null)
        {
            stats = container.stats;
        }
        else
        {
            PlayerBattleUnit playerUnit = FindObjectOfType<PlayerBattleUnit>();
            if (playerUnit != null)
            {
                stats = playerUnit.GetStats();
            }
        }

        if (stats == null) return;

        hpText.text = $"{stats.CurrentHp}/{stats.GetMaxHp()}";
        mpText.text = $"{stats.CurrentMp}/{stats.GetMaxMp()}";
        qiLiText.text = $"{stats.CurrentQiLi}/{stats.GetMaxQiLi()}";

        hpSlider.value = (float)stats.CurrentHp / stats.GetMaxHp();
        mpSlider.value = (float)stats.CurrentMp / stats.GetMaxMp();
        qiLiSlider.value = (float)stats.CurrentQiLi / stats.GetMaxQiLi();
    }
    private void OnEnable()
    {
        RefreshUI();
    }

    public void OnAvatarClick()
    {
        UIManager.Instance.ShowInventory();
    }
    public void ForceRefresh()
    {
        RefreshUI();
    }
}