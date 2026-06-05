using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    //BOSS记录
    private Dictionary<int, bool> bossDefeatedDict = new Dictionary<int, bool>();
    // 记录怪物死亡状态
    private Dictionary<string, List<int>> mazeMonsterDeath = new Dictionary<string, List<int>>();
    // 宝箱开启状态
    private Dictionary<string, bool> chestDict = new Dictionary<string, bool>();

    private void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); return; }
    }

    // ========== 怪物相关 ==========
    public void KillMonster(int id, string sceneName) {
        Debug.Log($"KillMonster 被调用，id={id}，场景={sceneName}");

        if (id >= 1000) // 假设 Boss ID 从 1000 开始
        {
            MarkBossDefeated(id);
        }

        if (!mazeMonsterDeath.ContainsKey(sceneName))
            mazeMonsterDeath[sceneName] = new List<int>();

        if (!mazeMonsterDeath[sceneName].Contains(id))
            mazeMonsterDeath[sceneName].Add(id);
    }

    public void MarkBossDefeated(int bossId) {
        bossDefeatedDict[bossId] = true;
    }
    public bool IsBossDefeated(int bossId)
    {
        return bossDefeatedDict.ContainsKey(bossId) && bossDefeatedDict[bossId];
    }

    public bool IsMonsterDead(int id)
    {
        string currentScene = SceneManager.GetActiveScene().name;
        bool isDead = mazeMonsterDeath.ContainsKey(currentScene) && mazeMonsterDeath[currentScene].Contains(id);
        return isDead;
    }

    public void ResetMazeMonsters(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName)) return;
        if (mazeMonsterDeath.ContainsKey(sceneName))
        {
            mazeMonsterDeath[sceneName].Clear();          
        }
    }

    // ========== 宝箱相关 ==========
    public void MarkChestOpened(string chestId)
    {
        if (!chestDict.ContainsKey(chestId))
        {
            chestDict.Add(chestId, true);
        }
        else
        {
            chestDict[chestId] = true;
        }
    }

    public bool IsChestOpened(string chestId)
    {
        return chestDict.ContainsKey(chestId) && chestDict[chestId];
    }

    // ========== 存档相关 ==========
    public void SavaGame(int slot)
    {
        SaveData data = new SaveData();

        if (PlayerStatsContainer.Instance != null && PlayerStatsContainer.Instance.stats != null)
        {
            var stats = PlayerStatsContainer.Instance?.stats;
            data.level = stats.CurrentLevel;
            data.currentHp = stats.CurrentHp;
            data.currentMp = stats.CurrentMp;
            data.currentQili = stats.CurrentQiLi;
            data.currentExp = stats.currentExp;
            data.totalExp = stats.totalExp;  
            data.gold = stats.gold;
            data.formationIndex = stats.currentFormationIndex;

            data.equippedItems = new List<string>();
            foreach (var equip in stats.equippedItems) {
                if (equip != null) {
                    data.equippedItems.Add(equip.itemName);
                }
            }

            data.learnedSkills = new List<string>();
            data.skillLevels = new Dictionary<string, int>();
            data.skillUses = new Dictionary<string, int>();

            foreach (var skill in stats.learnedSkills) {
                data.learnedSkills.Add(skill.itemName);
                data.skillLevels[skill.itemName] = stats.GetSkillLevel(skill);
                data.skillUses[skill.itemName] = stats.GetSkillUses(skill);
            }
        }
        
        data.sceneName = SceneManager.GetActiveScene().name;
        if (PlayerStatsContainer.Instance != null)
        {
            data.playerX = PlayerStatsContainer.Instance.transform.position.x;
            data.playerY = PlayerStatsContainer.Instance.transform.position.y;
            data.playerZ = PlayerStatsContainer.Instance.transform.position.z;
        }

        data.locationName = GetSceneDisplayName(data.sceneName);
        data.playTime = GetPlayTime();
        data.saveTime = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        data.inventory = new List<ItemSlotData>();
        foreach (var itemslot in Inventory.Instance.items)
        {
            data.inventory.Add(new ItemSlotData
            {
                itemId = itemslot.item.itemName,
                amount = itemslot.amount
            });
        }

        data.killedMonsters = new List<int>();
        foreach (var kvp in mazeMonsterDeath) {
            foreach (int id in kvp.Value)
            {
                data.killedMonsters.Add(id);
            }
        }

        data.openedChests = new List<string>();
        foreach (var kvp in chestDict)
        {
            if (kvp.Value) data.openedChests.Add(kvp.Key);
        }

        SaveSystem.Save(data,slot);
    }

    public void LoadGame(int slot)
    {
        SaveData data = SaveSystem.Load(slot);
        if (data == null) return;

        if (PlayerStatsContainer.Instance != null && PlayerStatsContainer.Instance.stats != null)
        {
            var stats = PlayerStatsContainer.Instance.stats;
            stats.CurrentLevel = data.level;
            stats.CurrentHp = data.currentHp;
            stats.CurrentMp = data.currentMp;
            stats.CurrentQiLi = data.currentQili;
            stats.currentExp = data.currentExp;
            stats.totalExp = data.totalExp;
            stats.gold = data.gold;
            stats.currentFormationIndex = data.formationIndex;

            stats.PerformLevelUp();
            stats.CurrentHp = data.currentHp;
            stats.CurrentMp = data.currentMp;
            stats.CurrentQiLi = data.currentQili;

            stats.equippedItems.Clear();
            if (data.equippedItems != null)
            {
                foreach (string equipName in data.equippedItems)
                {
                    EquipmentData equip = FindEquipmentByName(equipName);
                    if (equip != null)
                        stats.EquipItem(equip);
                }
                stats.RecalculateEquipmentBonus();
            }

            stats.learnedSkills.Clear();
            stats.skillLevel.Clear();
            stats.skillUseCount.Clear();

            if (data.learnedSkills != null)
            {
                foreach (string skillName in data.learnedSkills)
                {
                    SkillData skill = FindSkillByName(skillName);
                    if (skill != null)
                    {
                        stats.learnedSkills.Add(skill);
                        if (data.skillLevels != null && data.skillLevels.ContainsKey(skillName))
                            stats.skillLevel[skill] = data.skillLevels[skillName];
                        if (data.skillUses != null && data.skillUses.ContainsKey(skillName))
                            stats.skillUseCount[skill] = data.skillUses[skillName];
                    }
                }
            }
        }

        StartCoroutine(RestoreInventoryAfterLoad(data.inventory));

        mazeMonsterDeath.Clear();
        foreach (int id in data.killedMonsters)
        {
            string currentScene = data.sceneName;
            if (!mazeMonsterDeath.ContainsKey(currentScene))
                mazeMonsterDeath[currentScene] = new List<int>();
            if (!mazeMonsterDeath[currentScene].Contains(id))
                mazeMonsterDeath[currentScene].Add(id);
        }

        chestDict.Clear();
        foreach (string chestId in data.openedChests)
        {
            chestDict[chestId] = true;
        }

        Vector3 savedPosition = new Vector3(data.playerX, data.playerY, data.playerZ);
        SceneManager.LoadScene(data.sceneName);
        int savedFormationIndex = data.formationIndex;

        SceneManager.LoadScene(data.sceneName);
        StartCoroutine(RestoreAfterLoad(savedPosition, savedFormationIndex));
    }
    private IEnumerator RestoreInventoryAfterLoad(List<ItemSlotData> inventoryData) {
        yield return null;
        yield return null;
        yield return null;

        if (Inventory.Instance == null)
        {
            Debug.LogError("Inventory.Instance 为空");
            yield break;
        }

        if (inventoryData == null) {
            yield break;
        }

        Inventory.Instance.items.Clear();

        foreach (var itemslot in inventoryData)
        {
            ItemData item = FindItemByName(itemslot.itemId);
            if (item != null)
            {
                Inventory.Instance.AddItem(item, itemslot.amount);
            }
            else
            {
                Debug.LogWarning($"找不到物品: {itemslot.itemId}");
            }
        }
    }
    private IEnumerator RestoreAfterLoad(Vector3 position,int formationIndex) {
        yield return null;
        yield return null;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            player.transform.position = position;

            NavMeshAgent agent = player.GetComponent<NavMeshAgent>();
            if (agent != null && agent.isOnNavMesh)
            {
                agent.Warp(position);
            }
        }

        if (PlayerStatsContainer.Instance != null && PlayerStatsContainer.Instance.stats != null) {
            PlayerStatsContainer.Instance.stats.currentFormationIndex = formationIndex;
        }

        PlayerStatusBar statusBar = FindObjectOfType<PlayerStatusBar>();
        if (statusBar != null) {
            statusBar.ForceRefresh();
        }

        InventoryUI inventoryUI = FindObjectOfType<InventoryUI>();
        if (inventoryUI != null)
        {
            inventoryUI.RefreshAll();
        }
    }

    private float playTimeStart = 0f;

    private void Start()
    {
        playTimeStart += Time.time;
    }

    private float GetPlayTime() {
        return Time.time - playTimeStart + (PlayerPrefs.GetFloat("SavedPlayTime", 0f));
    }

    private string GetSceneDisplayName(string sceneName)
    {
        // 根据场景名返回显示名称
        switch (sceneName)
        {
            case "Migong01Scene": return "渝州竹林";
            case "Room01Scene": return "店铺";
            case "SampleScene": return "渝州西南";
            default: return sceneName;
        }
    }
    private ItemData FindItemByName(string itemName) {
        ItemData[] allItems = Resources.LoadAll<ItemData>("ItemData");
        foreach (var item in allItems)
        {
            if (item.itemName == itemName) {
                return item;
            }
        }
        Debug.LogWarning($"未找到物品: {itemName}");
        return null;
    }
    private EquipmentData FindEquipmentByName(string equipName)
    {
        EquipmentData[] allEquips = Resources.LoadAll<EquipmentData>("EquipData");
        foreach (var equip in allEquips)
        {
            if (equip.itemName == equipName) return equip;
        }
        return null;
    }

    private SkillData FindSkillByName(string skillName)
    {
        SkillData[] allSkills = Resources.LoadAll<SkillData>("Skill");
        foreach (var skill in allSkills)
        {
            if (skill.itemName == skillName) return skill;
        }
        return null;
    }
}
