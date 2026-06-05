using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ActionBar : MonoBehaviour
{
    [Header("UI ×é¼þ")]
    public Transform handleContainer;
    public float totalWidth = 800f;
    public float castStart = 600f;
    public int speedXishu = 8;

    private List<BattleUnit> units = new List<BattleUnit>();
    private List<RectTransform> handles = new List<RectTransform>();
    private List<float> progresses = new List<float>();
    private List<bool> isCasting = new List<bool>();
    private List<SkillData> pendingSkills = new List<SkillData>();
    private List<BattleUnit> pendingTargets = new List<BattleUnit>();

    private List<bool> hasTriggered = new List<bool>();

    public void ClearUnits()
    {
        foreach (var handle in handles)
            if (handle != null) Destroy(handle.gameObject);
        units.Clear();
        handles.Clear();
        progresses.Clear();
        isCasting.Clear();
        pendingSkills.Clear();
        pendingTargets.Clear();
        hasTriggered.Clear();
    }

    public void RegisterUnit(BattleUnit unit)
    {
        units.Add(unit);
        GameObject obj = new GameObject("Handle_" + unit.name);
        obj.transform.SetParent(handleContainer, false);
        Image img = obj.AddComponent<Image>();
        img.sprite = unit.portrait;
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(40, 40);
        handles.Add(rect);
        progresses.Add(0);
        isCasting.Add(false);
        pendingSkills.Add(null);
        pendingTargets.Add(null);
        hasTriggered.Add(false);
    }

    private void Update()
    {
        if (units.Count == 0) return;
        bool canMove = BattleManager.Instance.CanMove;

        for (int i = 0; i < units.Count; i++)
        {
            if (!units[i].IsAlive) continue;

            if (isCasting[i])
            {
                if (canMove)
                {
                    float castSpeed = units[i].yun * speedXishu;
                    progresses[i] += castSpeed * Time.deltaTime;
                }

                if (progresses[i] >= totalWidth)
                {
                    BattleManager.Instance.StartCoroutine(
                        BattleManager.Instance.CastSkillCoroutine(units[i], pendingSkills[i], pendingTargets[i])
                    );
                    progresses[i] = 0;
                    isCasting[i] = false;
                    hasTriggered[i] = false;
                }
                handles[i].anchoredPosition = new Vector2(progresses[i], 0);
                continue;
            }

            if (!canMove || hasTriggered[i]) continue;

            float normalSpeed = units[i].speed * speedXishu;
            progresses[i] += normalSpeed * Time.deltaTime;

            if (progresses[i] >= castStart && !hasTriggered[i])
            {
                hasTriggered[i] = true;
                progresses[i] = castStart;

                if (units[i] is PlayerBattleUnit player)
                {
                    BattleManager.Instance.OnPlayerReachTurn(player);
                }
                else
                {
                    EnemyBattleUnit enemy = (EnemyBattleUnit)units[i];
                    if (Random.value < 0.2f && enemy.data.skills != null && enemy.data.skills.Length > 0)
                    {
                        List<SkillData> attackSkills = new List<SkillData>();
                        foreach (var s in enemy.data.skills)
                        {
                            if (s.target == SkillTarget.SingleEnemy || s.target == SkillTarget.AllEnemies)
                                attackSkills.Add(s);
                        }
                        if (attackSkills.Count > 0)
                        {
                            SkillData skill = attackSkills[Random.Range(0, attackSkills.Count)];
                            isCasting[i] = true;
                            pendingSkills[i] = skill;
                            pendingTargets[i] = BattleManager.Instance.playerUnit;
                            enemy.IsCasting = true;
                            progresses[i] = castStart;
                            hasTriggered[i] = false;
                        }
                        else
                        {
                            BattleManager.Instance.OnEnemyReachTurn(enemy);
                        }
                    }
                    else
                    {
                        BattleManager.Instance.OnEnemyReachTurn(enemy);
                    }
                }
            }
            handles[i].anchoredPosition = new Vector2(progresses[i], 0);
        }
    }


    public void StartCast(int unitIndex, SkillData skill, BattleUnit target)
    {
        if (unitIndex < 0 || unitIndex >= units.Count) return;
        isCasting[unitIndex] = true;
        pendingSkills[unitIndex] = skill;
        pendingTargets[unitIndex] = target;
        progresses[unitIndex] = castStart;
    }

    public void StartCast(BattleUnit unit, SkillData skill, BattleUnit target)
    {
        SetHighlight(unit, false);

        foreach (var enemy in BattleManager.Instance.enemyUnits)
        {
            if (enemy != null)
                enemy.SetHpTextVisible(false);
        }

        if (unit is PlayerBattleUnit player) player.StartCasting();
        int index = units.IndexOf(unit);
        if (index >= 0) StartCast(index, skill, target);
    }

    public void InterruptCast(BattleUnit unit)
    {
        int index = units.IndexOf(unit);
        if (index >= 0 && isCasting[index])
        {
            isCasting[index] = false;
            pendingSkills[index] = null;
            pendingTargets[index] = null;
            progresses[index] = 0;
            handles[index].anchoredPosition = new Vector2(0, 0);
            hasTriggered[index] = false;
        }
    }
    public void ResetTrigger(BattleUnit unit)
    {
        int index = units.IndexOf(unit);
        if (index >= 0)
        {
            hasTriggered[index] = false;
        }
    }
    public void ResetUnitProgress(BattleUnit unit)
    {
        int index = units.IndexOf(unit);
        if (index >= 0)
        {
            hasTriggered[index] = false;
            progresses[index] = 0;
            handles[index].anchoredPosition = new Vector2(0, 0);

            if (unit is PlayerBattleUnit player)
            {
                player.OnActionReset();
            }
        }
    }

    public void SetHighlight(BattleUnit unit, bool highlight)
    {
        int index = units.IndexOf(unit);
        if (index >= 0 && index < handles.Count && handles[index] != null)
        {
            Image img = handles[index].GetComponent<Image>();
            if (img != null) img.color = highlight ? Color.red : Color.white;
        }
    }

    public void RemoveUnit(BattleUnit unit)
    {
        int index = units.IndexOf(unit);
        if (index >= 0)
        {
            if (handles[index] != null) Destroy(handles[index].gameObject);
            units.RemoveAt(index);
            handles.RemoveAt(index);
            progresses.RemoveAt(index);
            isCasting.RemoveAt(index);
            pendingSkills.RemoveAt(index);
            pendingTargets.RemoveAt(index);
            hasTriggered.RemoveAt(index);
        }
    }
}