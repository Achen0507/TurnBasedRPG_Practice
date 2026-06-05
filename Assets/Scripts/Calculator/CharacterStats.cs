using System;
using System.Collections.Generic;
using UnityEngine;

public class CharacterStats {
    
    public Sprite portrait;

    [Header("战斗属性")]
    public int baseAttack ;
    public int baseDefense ;
    public float baseSpeed ;
    public float baseYun;

    [Header("基础属性")]
    public int baseMaxHp;
    public int baseMaxMp ;
    public int baseMaxQiLi ;
    public int baseExp;

    [Header("每集成长系数")]
    public float hpGrowthPerLevel ;
    public float mpGrowthPerLevel ;
    public float qiliGrowthPerLevel ;
    public float expGrowthPerLevel;

    public float attackGrowthPerLevel ;
    public float defendGrowthPerLevel;
    public float speedGrowthPerLevel ;
    public float yunGrowthPerLevel;

    [Header("每集成长系数")]
    public int currentFormationIndex = -1; // -1=中间, 0=风,1=雷,2=水,3=火,4=土

    // ========== 装备列表 ==========
    public List<EquipmentData> equippedItems = new List<EquipmentData>();

    // ========== 法术系统 ==========
    public List<SkillData> learnedSkills = new List<SkillData>();
    public Dictionary<SkillData, int> skillLevel = new Dictionary<SkillData, int>();
    public Dictionary<SkillData,int> skillUseCount = new Dictionary<SkillData,int>();

    // ========== 装备加成 ==========
    private int cachedEquipAttack = 0;
    private int cachedEquipDefense = 0;
    private float cachedEquipSpeed = 0;
    private float cachedEquipYun = 0;
    private int cachedEquipHp = 0;
    private int cachedEquipMp = 0;
    public int equipHpRegenBonus = 0;
    public int equipMpRegenBonus = 0;
    public float equipExpBonus = 0;

    // ========== 临时加成（战斗 Buff） ==========
    private int tempBonusAttack = 0;
    private int tempBonusDefense = 0;
    private float tempBonusSpeed = 0f;  // 添加临时速度加成

    [Header("当前状态")]
    public int currentHp;
    public int currentMp;
    public int currentQiLi;
    public int currentExp = 0;
    public int totalExp = 0;
    public int gold = 50;

    // 事件：当数值发生变化时通知UI
    public event Action OnHpChanged;
    public event Action OnMpChanged;
    public event Action OnQiLiChanged;
    public event Action OnAttackChanged; 
    public event Action OnDefenseChanged;
    public event Action OnSpeedChanged;
    public event Action OnLevelUp;  //升级事件
    public event Action OnExpChanged;
    public event System.Action OnNewSkillLearned; 

    // 当前等级（需要外部设置）
    public int CurrentLevel { get; set; } = 1;

    public int CurrentHp { get => currentHp;
        set {
            int newValue = Mathf.Clamp(value, 0, GetMaxHp());
            if (currentHp != newValue) {
                currentHp = newValue;
                OnHpChanged?.Invoke();  
            }
        }
    }
    public int CurrentMp
    {
        get => currentMp;
        set
        {
            int newValue = Mathf.Clamp(value, 0, GetMaxMp());
            if (currentMp != newValue)
            {
                currentMp = newValue;
                OnMpChanged?.Invoke();
            }
        }
    }
    public int CurrentQiLi
    {
        get => currentQiLi;
        set
        {
            int newValue = Mathf.Clamp(value, 0, GetMaxQiLi());
            if (currentQiLi != newValue)
            {
                currentQiLi = newValue;
                OnQiLiChanged?.Invoke();
            }
        }
    }

    public CharacterStats(CharacterData data, int level) {
        // 从 data 复制基础值
        portrait = data.portrait;
        baseMaxHp = data.baseMaxHp;
        baseMaxMp = data.baseMaxMp;
        baseMaxQiLi = data.baseMaxQiLi;
        baseExp = data.baseExp;
        baseAttack = data.baseAttack;
        baseDefense = data.baseDefense;
        baseSpeed = data.baseSpeed;
        baseYun = data.baseYun;
        hpGrowthPerLevel = data.hpGrowthPerLevel;
        mpGrowthPerLevel = data.mpGrowthPerLevel;
        qiliGrowthPerLevel = data.qiliGrowthPerLevel;
        expGrowthPerLevel = data.expGrowthPerLevel;
        attackGrowthPerLevel = data.attackGrowthPerLevel;
        defendGrowthPerLevel = data.defenseGrowthPerLevel;
        speedGrowthPerLevel = data.speedGrowthPerLevel;

        // 初始化等级和当前值
        CurrentLevel = level;
        CurrentHp = GetMaxHp();
        CurrentMp = GetMaxMp();
        CurrentQiLi = GetMaxQiLi();

        // 添加初始法术
        if (data.initialSkill != null) {
            learnedSkills.Add(data.initialSkill);
            skillLevel[data.initialSkill] = 1;
            skillUseCount[data.initialSkill] = 0;
        }
    }

    // ========== 装备管理 ==========
    public void EquipItem(EquipmentData equip)
    {
        if (equip == null) return;

        if (equip.equipmentType != EquipmentType.Accessory) {
            // 检查是否已装备同类型
            var existing = equippedItems.Find(i => i != null && i.equipmentType == equip.equipmentType);
        if (existing != null)
        {
            UnequipItem(existing);
            }
        }

        equippedItems.Add(equip);
        RecalculateEquipmentBonus();
    }

    public void UnequipItem(EquipmentData equip) {
        if (equip == null) return;
        equippedItems.Remove(equip);
        RecalculateEquipmentBonus();
    }

    public void RecalculateEquipmentBonus() {
        cachedEquipAttack = 0;
        cachedEquipDefense = 0;
        cachedEquipSpeed = 0;
        cachedEquipYun = 0;
        cachedEquipHp = 0;
        cachedEquipMp = 0;
        equipHpRegenBonus = 0;
        equipMpRegenBonus = 0;
        equipExpBonus = 0;

        foreach (var item in equippedItems)
        {
            if (item == null) continue;
            cachedEquipAttack += item.attackBonus;
            cachedEquipDefense += item.defenseBonus;
            cachedEquipSpeed += item.speedBonus;
            cachedEquipYun += item.yunBonus;
            cachedEquipHp += item.hpBonus;
            cachedEquipMp += item.mpBonus;
            equipHpRegenBonus += item.hpRegenBonus;
            equipMpRegenBonus += item.mpRegenBonus;
            equipExpBonus += item.expBonus;
        }

        OnAttackChanged?.Invoke();
        OnDefenseChanged?.Invoke();
        OnSpeedChanged?.Invoke();
        OnHpChanged?.Invoke();
        OnMpChanged?.Invoke();
    }

    public int GetMaxHp()=> baseMaxHp + Mathf.FloorToInt(hpGrowthPerLevel * (CurrentLevel - 1)+cachedEquipHp);
    public int GetMaxMp() => baseMaxMp + Mathf.FloorToInt(mpGrowthPerLevel * (CurrentLevel - 1)+cachedEquipMp);
    public int GetMaxQiLi() => baseMaxQiLi + Mathf.FloorToInt(qiliGrowthPerLevel * (CurrentLevel - 1));
    public int GetRequiredExp() => baseExp + Mathf.FloorToInt(expGrowthPerLevel * (CurrentLevel - 1));

    /// <summary>
    /// 最终攻击力 = 基础 + 等级成长 + 装备 + 临时Buff
    /// </summary>
    public int GetAttack() => baseAttack + Mathf.FloorToInt(attackGrowthPerLevel * (CurrentLevel - 1) + cachedEquipAttack + tempBonusAttack);
    /// <summary>
    /// 最终防御力 = 基础 + 等级成长 + 装备 + 临时Buff
    /// </summary>
    public int GetDefense() => baseDefense + Mathf.FloorToInt(defendGrowthPerLevel * (CurrentLevel - 1)) + cachedEquipDefense + tempBonusDefense;
    // 速度计算方法
    public float GetSpeed() => baseSpeed + (speedGrowthPerLevel * (CurrentLevel - 1)) + cachedEquipSpeed + tempBonusSpeed;
    public float GetYun() => baseYun + (yunGrowthPerLevel * (CurrentLevel - 1)) + cachedEquipYun;
    // 获取法术等级
    public int GetSkillLevel(SkillData skill) {
        return skillLevel.ContainsKey(skill) ? skillLevel[skill] : 1;
    }
    // 获取法术咏唱时间
    public float GetYunTime(SkillData skill) {
        int level = GetSkillLevel(skill);
        if (level > 4) return 0;

        float yunValue = 1 + (GetYun() / 10f);
        float time = skill.baseCastTime / yunValue;
        time -= (level - 1) * skill.caseTimePerLevel;

        return Mathf.Max(0, time);
    }

    // 使用法术（增加次数，检查升级）
    public void UseSkill(SkillData skill) {
        if (!skillUseCount.ContainsKey(skill))
            skillUseCount[skill] = 0;

        skillUseCount[skill]++;

        // 检查解锁新技能
        if (skill.unlocks != null) {
            foreach (var unlock in skill.unlocks)
            {
                if (skillUseCount[skill] >= unlock.requiredUses && !learnedSkills.Contains(unlock.newSkill))
                {
                    LearnSkill(unlock.newSkill);
                    Debug.Log($"使用 {skill.itemName} {unlock.requiredUses} 次，学会 {unlock.newSkill.itemName}");
                }
            }
        }


        int currentLevel = GetSkillLevel(skill);
        if (currentLevel < 4) {
            int nextLevelUses = skill.upgradeUses[currentLevel];
            if (skillUseCount[skill] >= nextLevelUses) {
                skillLevel[skill] = currentLevel + 1; 
                Debug.Log($"法术 {skill.itemName} 升级到 {currentLevel + 1} 级！");
            }
        }
    }
    public int GetSkillUses(SkillData skill)
    {
        return skillUseCount.ContainsKey(skill) ? skillUseCount[skill] : 0;
    }

    // 获取当前等级需要的升级使用次数
    public int GetRequiredUsesForNextLevel(SkillData skill)
    {
        int currentLevel = GetSkillLevel(skill);
        if (currentLevel >= 4 || skill.upgradeUses == null) return 0;
        if (currentLevel < skill.upgradeUses.Length)
            return skill.upgradeUses[currentLevel];
        return 0;
    }

    // 学习新法术
    public void LearnSkill(SkillData skill)
    {
        if (!learnedSkills.Contains(skill))
        {
            learnedSkills.Add(skill);
            skillLevel[skill] = 1;
            skillUseCount[skill] = 0;

            if (OnNewSkillLearned != null)
                OnNewSkillLearned();

            Debug.Log($"学会法术 {skill.itemName}");
        }
    }
    public void Init(int level) {
        CurrentLevel = level;
        CurrentHp = GetMaxHp();
        CurrentMp = GetMaxMp();
        CurrentQiLi = GetMaxQiLi();
    }
    public void AddExp(int exp)
    {
        if (exp < 0) return;

        // 应用经验加成
        int finalExp = exp + Mathf.FloorToInt(exp * equipExpBonus);
        currentExp += finalExp;
        totalExp += finalExp;  

        int required = GetRequiredExp();
        while (currentExp >= required)
        {
            currentExp -= required;
            CurrentLevel++;
            required = GetRequiredExp();
            PerformLevelUp();

            PlayerStatusBar statusBar = UnityEngine.Object.FindObjectOfType<PlayerStatusBar>();
            if (statusBar != null) statusBar.ForceRefresh();
        }
        OnExpChanged?.Invoke();  
        OnLevelUp?.Invoke();
    }

    public void PerformLevelUp()
    {
        CurrentHp = GetMaxHp();
        CurrentMp = GetMaxMp();
        CurrentQiLi = GetMaxQiLi();

        OnAttackChanged?.Invoke();
        OnDefenseChanged?.Invoke();
        OnSpeedChanged?.Invoke();
        OnLevelUp?.Invoke();
        Debug.Log($"升级后: 攻击力={GetAttack()}, 防御力={GetDefense()}, 速度={GetSpeed()}, 运={GetYun()}");
    }

    public void AddGold(int amount)
    {
        if (amount <= 0) return;
        gold += amount;
    }
    public void Revive(int reviveHp)
    {
        if (CurrentHp <= 0)
        {
            CurrentHp = reviveHp;
        }
    }

    // ========== 临时 Buff ==========
    public void AddTempAttack(int value)
    {
        tempBonusAttack += value;
        OnAttackChanged?.Invoke();
    }
    public void AddTempDefense(int value)
    {
        tempBonusDefense += value;
        OnDefenseChanged?.Invoke();
    }
    public void AddTempSpeed(float value)
    {
        tempBonusSpeed += value;
        OnSpeedChanged?.Invoke();
    }

    public void ClearTempBonuses()
    {
        tempBonusAttack = 0;
        tempBonusDefense = 0;
        tempBonusSpeed = 0f;
        OnAttackChanged?.Invoke();
        OnDefenseChanged?.Invoke();
        OnSpeedChanged?.Invoke();
    }  
}
