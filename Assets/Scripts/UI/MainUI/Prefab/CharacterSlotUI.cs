using System;
using UnityEngine;
using UnityEngine.UI;

public class CharacterSlotUI : MonoBehaviour
{
    [Header("基本信息")]
    public Image portrait;
    public Text nameText;
    public Button button;

    [Header("状态条")]
    public Slider hpSlider;
    public Slider mpSlider;
    public Slider qiliSlider;
    public Text hpText;
    public Text mpText;
    public Text qiliText;

    private int index;
    private Action<int> OnSelect;
    private CharacterStats stats;

    public void Init(int idx, string name,Action<int> callback,CharacterStats characterStats) {
        index = idx;
        OnSelect = callback;
        stats = characterStats;

        if (nameText != null) nameText.text = name;
        if (button != null) button.onClick.AddListener(() => OnSelect?.Invoke(index));

        if (stats != null)
        {
            stats.OnHpChanged += UpdateUI;
            stats.OnMpChanged += UpdateUI;
            stats.OnQiLiChanged += UpdateUI;
            UpdateUI();
        }
    }
    private void UpdateUI() {
        if (stats == null) return;

        if (hpSlider != null)
        {
            hpSlider.maxValue = stats.GetMaxHp();
            hpSlider.value = stats.CurrentHp;
            if (hpText != null) hpText.text = $"{stats.CurrentHp}/{stats.GetMaxHp()}";
        }

        if (mpSlider != null)
        {
            mpSlider.maxValue = stats.GetMaxMp();
            mpSlider.value = stats.CurrentMp;
            if (mpText != null) mpText.text = $"{stats.CurrentMp}/{stats.GetMaxMp()}";
        }

        if (qiliSlider != null)
        {
            qiliSlider.maxValue = stats.GetMaxQiLi();
            qiliSlider.value = stats.CurrentQiLi;
            if (qiliText != null) qiliText.text = $"{stats.CurrentQiLi}/{stats.GetMaxQiLi()}";
        }
    }

    private void OnDestroy()
    {
        if (stats != null)
        {
            stats.OnHpChanged -= UpdateUI;
            stats.OnMpChanged -= UpdateUI;
            stats.OnQiLiChanged -= UpdateUI;
        }
    }
}
