using UnityEngine;
using UnityEngine.UI;

public class SaveSlotUI : MonoBehaviour
{
    public Text slotIndexText;
    public Text locationText;
    public Text levelText;
    public Text playTimeText;
    public Text saveTimeText;
    public Image highlight;

    public void SetData(int index, SaveData data)
    {
        if (slotIndexText == null) return;
        slotIndexText.text = $"´æµµ {index}";
        if (locationText != null) locationText.text = data.locationName;
        if (levelText != null) levelText.text = $"µÈ¼¶ {data.level}";
        if (playTimeText != null) playTimeText.text = FormatPlayTime(data.playTime);
        if (saveTimeText != null) saveTimeText.text = data.saveTime;
    }

    public void SetEmpty(int index)
    {
        if (slotIndexText == null) return;
        slotIndexText.text = $"´æµµ {index}";
        if (locationText != null) locationText.text = "¿Õ";
        if (levelText != null) levelText.text = "";
        if (playTimeText != null) playTimeText.text = "";
        if (saveTimeText != null) saveTimeText.text = "";
    }

    private string FormatPlayTime(float seconds) {
        int hours = Mathf.FloorToInt(seconds / 3600);
        int minutes = Mathf.FloorToInt((seconds % 3600) / 60);
        return $"{hours}:{minutes}";
    }

    public void SetHighlight(bool show)
    {
        if (highlight != null)
            highlight.gameObject.SetActive(show);
    }
}
