using System.Collections;
using UnityEngine;

public class PlayerBattleUnit : BattleUnit
{
    private CharacterStats stats;
    public Animator anim;
    private bool isDefending = false;
    private bool isCasting = false;

    [Header("战斗设置")]
    public float defendDefenseMultiplier = 1.5f;

    public new bool IsAlive => stats != null && stats.CurrentHp > 0;

    public CharacterStats GetStats() => stats;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    public void Initialized(CharacterData data, int level)
    {
        PlayerStatsContainer container = FindObjectOfType<PlayerStatsContainer>();
        if (container != null && container.stats != null)
        {
            stats = container.stats;
        }
        else
        {
            stats = new CharacterStats(data, level);
        }
        base.speed = stats.GetSpeed();
        base.yun = stats.GetYun();
        base.portrait = data.portrait;
    }

    public void SwitchToBattleMode()
    {
        if (anim == null) return;
        int battleLayerIndex = anim.GetLayerIndex("Battle");
        int baseLayerIndex = anim.GetLayerIndex("Base");
        if (battleLayerIndex != -1) anim.SetLayerWeight(battleLayerIndex, 1f);
        if (baseLayerIndex != -1) anim.SetLayerWeight(baseLayerIndex, 0f);
    }

    public void SwitchToFieldMode()
    {
        if (anim == null) return;
        int battleLayerIndex = anim.GetLayerIndex("Battle");
        int baseLayerIndex = anim.GetLayerIndex("Base");
        if (battleLayerIndex != -1) anim.SetLayerWeight(battleLayerIndex, 0f);
        if (baseLayerIndex != -1) anim.SetLayerWeight(baseLayerIndex, 1f);
    }

    public void PlayAttackAnimation() { if (anim != null) anim.SetTrigger("Action"); }
    public void PlayCastAnimation() { if (anim != null) anim.SetTrigger("Cast"); }
    public void PlayHitAnimation() { if (anim != null) anim.SetTrigger("Hit"); }
    public void PlayDefendAnimation() { if (anim != null) anim.SetTrigger("Defend"); }
    public void PlayDieAnimation() { if (anim != null) anim.SetTrigger("Die"); }
    public void PlayVictoryAnimation() { if (anim != null) anim.SetTrigger("Victory"); }

    public void SetDefending(bool defending)
    {
        isDefending = defending;
        if (!defending) return;
        int currentDefense = stats.GetDefense();
        int bonus = Mathf.FloorToInt(currentDefense * (defendDefenseMultiplier - 1));
        stats.AddTempDefense(bonus);
    }

    public void ClearDefense()
    {
        if (!isDefending) return;
        stats.ClearTempBonuses();
        isDefending = false;
    }

    public void StartCasting() => isCasting = true;

    public void InterruptCast()
    {
        if (!isCasting) return;
        isCasting = false;
        BattleManager.Instance.InterruptCast(this);
    }

    public void TakeDamage(int damage)
    {
        if (stats == null) return;
        int finalDamage = Mathf.Max(1, damage - stats.GetDefense());
        stats.currentHp -= finalDamage;
        PlayHitAnimation();

        if (isCasting) InterruptCast();

        if (stats.CurrentHp <= 0)
        {
            PlayDieAnimation();
            Die();
        }
    }

    public int GetAttackPower() => stats?.GetAttack() ?? 0;

    protected override void Die()
    {
        PlayDieAnimation();
        BattleManager.Instance.EndBattle(false);
        Destroy(gameObject, 3f);
    }

    public int GetCurrentHp() => stats?.CurrentHp ?? 0;
    public int GetMaxHp() => stats?.GetMaxHp() ?? 0;

    protected override void OnActionReady()
    {
        BattleManager.Instance.OnPlayerReachTurn(this);
    }

    public void ExecuteAttack(EnemyBattleUnit target)
    {
        StartCoroutine(ExecuteAttackCoroutine(target));
    }

    private IEnumerator ExecuteAttackCoroutine(EnemyBattleUnit target)
    {
        PlayAttackAnimation();
        yield return new WaitForSeconds(0.3f);

        if (target != null && target.IsAlive)
        {
            target.InterruptCast();

            int damage = GetAttackPower();
            target.TakeDamage(damage);
        }

        yield return new WaitForSeconds(0.5f);

        BattleManager.Instance.CheckBattleEnd();

        ActionBar actionBar = FindObjectOfType<ActionBar>();
        if (actionBar != null) actionBar.ResetUnitProgress(this);
    }

    public void ExecuteDefend()
    {
        StartCoroutine(DefendCoroutine());
    }
    private IEnumerator DefendCoroutine() {
        PlayDefendAnimation();
        yield return new WaitForSeconds(0.3f);

        int currentDefense = stats.GetDefense();
        int bonus = Mathf.FloorToInt(currentDefense * (defendDefenseMultiplier - 1));
        stats.AddTempDefense(bonus);
        isDefending = true;

        BattleManager.Instance.actionBar.ResetUnitProgress(this);
    }
    public void OnActionReset()
    {
        stats.ClearTempBonuses();
        isDefending = false;
    }

    public void Heal(int amount) {
        int newHp = Mathf.Min(stats.GetMaxHp(), stats.CurrentHp + amount);
        stats.CurrentHp = newHp;
        Debug.Log($"恢复 {amount} HP，当前 {stats.CurrentHp}/{stats.GetMaxHp()}");
    }

    public void RestoreMana(int amount)
    {
        int newMp = Mathf.Min(stats.GetMaxMp(), stats.CurrentMp + amount);
        stats.CurrentMp = newMp;
        Debug.Log($"恢复 {amount} MP，当前 {stats.CurrentMp}/{stats.GetMaxMp()}");
    }
}