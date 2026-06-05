using UnityEngine;
using UnityEngine.UI;

public class SkillSlotUI : MonoBehaviour
{
    public Text skillNameText;
    public Text mpCostText;
    public Text levelText;
    public Text usesText;
    public Image highlightImage;
    public Button button;

    public SkillData skillData { get; private set; }

    public void Init(SkillData skill, int level, int currentUses, int requiredUses,int currentMp, System.Action<SkillData> onSelect,
        System.Action<SkillData> onUse)
    {
        this.skillData = skill;

        skillNameText.text = skill.itemName;
        mpCostText.text = skill.mpCost.ToString();
        levelText.text = level.ToString();

        if (requiredUses > 0) usesText.text = currentUses.ToString();

        bool canUse = currentMp >= skill.mpCost;
        button.interactable = canUse;

        if (!canUse)
        {
            skillNameText.color = Color.grey;
            mpCostText.color = Color.grey;
            levelText.color = Color.grey;
        }

        button.onClick.AddListener(() => onSelect?.Invoke(skill));

        var trigger = gameObject.AddComponent<UnityEngine.EventSystems.EventTrigger>();
        var entry = new UnityEngine.EventSystems.EventTrigger.Entry();
        entry.eventID = UnityEngine.EventSystems.EventTriggerType.PointerClick;
        entry.callback.AddListener((data) => {
            var clickData = (UnityEngine.EventSystems.PointerEventData)data;
            if (clickData.clickCount == 2)
                onUse?.Invoke(skill);
        });
        trigger.triggers.Add(entry);
    }
    public void SetHighlight(bool highlight)
    {
        if (highlightImage != null)
            highlightImage.gameObject.SetActive(highlight);
    }
}
