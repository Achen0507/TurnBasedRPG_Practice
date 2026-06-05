using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkillPage : MonoBehaviour
{
    [Header("Tab 按钮")]
    public Button windTab;
    public Button thunderTab;
    public Button waterTab;
    public Button fireTab;
    public Button earthTab;
    public Button qiTab;

    [Header("技能列表")]
    public Transform skillListContainer;
    public GameObject skillSlotPrefab;

    [Header("描述区域")]
    public Text detailDesc;

    private List<SkillSlotUI> skillSlots = new List<SkillSlotUI>();
    private SkillType currentType = SkillType.Wind;

    private void Start()
    {
        windTab.onClick.AddListener(() => SetSkillType(SkillType.Wind));
        thunderTab.onClick.AddListener(() => SetSkillType(SkillType.Thunder));
        waterTab.onClick.AddListener(() => SetSkillType(SkillType.Water));
        fireTab.onClick.AddListener(() => SetSkillType(SkillType.Fire));
        earthTab.onClick.AddListener(() => SetSkillType(SkillType.Earth));
        qiTab.onClick.AddListener(() => SetSkillType(SkillType.Qili));

        var stats = PlayerStatsContainer.Instance?.stats;
        if (stats != null)
        {
            stats.OnNewSkillLearned += Refresh;
            stats.OnExpChanged += Refresh;
        }
        Refresh();
    }

    private void SetSkillType(SkillType type) {
        currentType = type;
        Refresh();
    }
    private void Refresh()
    {
        foreach (var slot in skillSlots) Destroy(slot.gameObject);
        skillSlots.Clear();

        // 获取玩家已学习的技能
        var player = GameObject.FindGameObjectWithTag("Player");
        var container = player?.GetComponent<PlayerStatsContainer>();
        var stats = container?.stats;

        if (stats == null || stats.learnedSkills == null) return;

        foreach (var skill in stats.learnedSkills)
        {
            if (skill.skillType != currentType) continue;
            var slotObj = Instantiate(skillSlotPrefab, skillListContainer);
            var slotUI = slotObj.GetComponent<SkillSlotUI>();

            int currentUses = stats.GetSkillUses(skill);
            int requiredUses = GetRequiredUses(skill, stats.GetSkillLevel(skill));
            int currentMp = stats.CurrentMp;
            slotUI.Init(skill, stats.GetSkillLevel(skill), currentUses, requiredUses, currentMp, OnSkillSelected, OnSkillUsed);
            skillSlots.Add(slotUI);
        }
        if (detailDesc != null) detailDesc.text = "";
    }

    private int GetRequiredUses(SkillData skill, int level) {
        if (skill.upgradeUses == null || level >= skill.upgradeUses.Length) return 0;
        return skill.upgradeUses[level];
    }

    private void OnSkillSelected(SkillData skill) {
        if (detailDesc != null) detailDesc.text = skill.description;

        foreach (var slot in skillSlots) {
            slot.SetHighlight(slot.skillData == skill);
        }
    }

    private void OnSkillUsed(SkillData skill) {
        var player = GameObject.FindGameObjectWithTag("Player");
        var container = player?.GetComponent<PlayerStatsContainer>();
        var stats = container?.stats;
        if (stats == null) return;

        // 只有治疗类技能才能在背包中使用
        if (skill.target != SkillTarget.Self && skill.target != SkillTarget.SingleAlly&& skill.target != SkillTarget.AllAllies)
        {
            return;
        }

        if (stats.CurrentMp < skill.mpCost) return;

        stats.CurrentMp -= skill.mpCost;

        if (skill.target ==SkillTarget.AllAllies||skill.target ==SkillTarget.SingleAlly|| skill.target == SkillTarget.Self)
        {
            stats.CurrentHp = Mathf.Min(stats.GetMaxHp(), stats.CurrentHp + skill.baseDamage);
        }

        stats.UseSkill(skill);

        Refresh();
    }

    private void OnDestroy()
    {
        var stats = PlayerStatsContainer.Instance?.stats;
        if (stats != null)
        {
            stats.OnNewSkillLearned -= Refresh;
            stats.OnExpChanged -= Refresh;
        }
    }

}
