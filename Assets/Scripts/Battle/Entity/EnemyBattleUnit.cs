using UnityEngine;
using UnityEngine.UI;

public class EnemyBattleUnit : BattleUnit
{
    public EnemyData data;
    public int monsterId;
    public int originalMonsterId;  // 大地图上的原始怪物 ID
    private Animator anim;

    private int currentHp;
    private bool isCasting = false;

    private Text hpText;
    private Canvas parentCanvas;

    public bool isBoss = false;
    public int revealHpThreshold = 70; // 低于 70% 血量时显示具体数值


    public string UnitName => data?.enemyName ?? "未知";
    public int CurrentHp => currentHp;
    public int MaxHp => data?.maxHp ?? 0;
    public new bool IsAlive => currentHp > 0;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        if (GetComponent<EnemyClickReceiver>() == null)
        {
            gameObject.AddComponent<EnemyClickReceiver>();
        }
        var agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        if (agent != null)
            agent.enabled = false;
    }

    public void SwitchToBattleMode()
    {
        if (anim == null) return;

        int battleLayerIndex = anim.GetLayerIndex("Battle");
        int baseLayerIndex = anim.GetLayerIndex("Base");

        if (battleLayerIndex != -1)
            anim.SetLayerWeight(battleLayerIndex, 1f);
        if (baseLayerIndex != -1)
            anim.SetLayerWeight(baseLayerIndex, 0f);
    }

    public void SwitchToFieldMode()
    {
        if (anim == null) return;

        int battleLayerIndex = anim.GetLayerIndex("Battle");
        int baseLayerIndex = anim.GetLayerIndex("Base");

        if (battleLayerIndex != -1)
            anim.SetLayerWeight(battleLayerIndex, 0f);
        if (baseLayerIndex != -1)
            anim.SetLayerWeight(baseLayerIndex, 1f);
    }
    public void PlayAttackAnimation()
    { 
        Animator anim = GetComponent<Animator>();
        if (anim != null)
        {
            anim.SetTrigger("Action");
        }
    }
    public void PlayCastAnimation()
    { 
        if (anim != null) anim.SetTrigger("Cast");
    }
    public void PlayHitAnimation()
    {
        if (anim != null) anim.SetTrigger("Hit");
    }

    public void PlayDieAnimation()
    {
        if (anim != null) anim.SetTrigger("Die");
    }
    public void Initialize(int id, EnemyData enemyData)
    {
        monsterId = id;
        data = enemyData;
        currentHp = data.maxHp;

        //行动条属性
        speed = data.speed + Random.Range(-2f, 2f);
        yun = data.yunSpeed + Random.Range(-1f, 1f);
        portrait = data.portrait;

        base.IsAlive = true;


        if (data != null)
        {
            currentHp = data.maxHp;
        }


        SwitchToBattleMode();

        CreateHpText();
        UpdateHpText();
    }
    private void CreateHpText()
    {
        parentCanvas = FindObjectOfType<Canvas>();
        if (parentCanvas == null) return;

        GameObject textObj = new GameObject("EnemyHpText_" + UnitName);
        textObj.transform.SetParent(parentCanvas.transform, false);
        hpText = textObj.AddComponent<Text>();

        hpText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        hpText.fontSize = 20;
        hpText.color = Color.white;
        hpText.alignment = TextAnchor.MiddleCenter;

        Outline outline = textObj.AddComponent<Outline>();
        outline.effectColor = Color.black;
        outline.effectDistance = new Vector2(1, -1);

        SetHpTextVisible(false);
    }
    public void SetHpTextVisible(bool visible)
    {
        if (hpText != null)
            hpText.gameObject.SetActive(visible);
    }

    public void UpdateHpText()
    {
        if (hpText != null)
        {
            if (isBoss && currentHp > data.maxHp * revealHpThreshold / 100f)
            {
                hpText.text = "???/???";
            }
            else {
                int displayHp = Mathf.Max(0, currentHp); 
                hpText.text = $"{displayHp}/{data.maxHp}";
            }             
        }
    }

    private void Update()
    {
        if (hpText != null && Camera.main != null)
        {
            Vector3 worldPos = transform.position + Vector3.up * 2f;
            Vector2 screenPos = Camera.main.WorldToScreenPoint(worldPos);
            hpText.transform.position = screenPos;
        }
    }

    public void TakeDamage(int damage)
    {
        int finalDamage = Mathf.Max(1, damage - data.defense);
        currentHp -= finalDamage;
        PlayHitAnimation();
        UpdateHpText();

        InterruptCast();

        if (currentHp <= 0) Die();
    }
    public int GetAttackPower() => data?.attack ?? 0;
    public void InterruptCast()
    {
        if (isCasting)
        {
            BattleManager.Instance.actionBar.InterruptCast(this);
            isCasting = false;
            Debug.Log($"{UnitName} 施法被打断");
        }
    }

    protected override void Die()
    {
        base.Die();
        PlayDieAnimation();
        BattleManager.Instance.actionBar?.RemoveUnit(this);
        Destroy(gameObject, 3f);
    }
    protected override void OnActionReady()
    {
        BattleManager.Instance.OnEnemyReachTurn(this);
    }
    protected void OnDestroy()
    {
        if (hpText != null)
            Destroy(hpText.gameObject);
    }
}