using Battle;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class BattleManager : MonoBehaviour
{
    public static BattleManager Instance { get; private set; }

    [Header("Prefab")]
    public GameObject enemyPrefab;

    [Header("站位点")]
    public Transform[] playerSpawnPoint;
    public Transform centerPosition;
    private int currentPositionIndex = 5;  // 5表示中间

    [Header("法阵特效")]
    public GameObject formationCirclePrefab;
    public GameObject formationCircleInstance;

    [Header("敌人站位点")]
    public Transform[] enemySpawnPoints;

    [Header("战斗状态")]
    public bool isInBattle = true;
    private bool isExecuting = false;

    // ========== 状态控制 ==========
    private bool isCommandMenuOpen = false;
    private bool isSelectingTarget = false;
    private SkillData pendingSkill = null; //法术
    private ItemData pendingItem = null; //物品

    public bool CanMove => !isCommandMenuOpen && !isSelectingTarget;

    // ========== 战斗单位 ==========
    public List<EnemyBattleUnit> enemyUnits = new List<EnemyBattleUnit>();
    public PlayerBattleUnit playerUnit;
    public ActionBar actionBar;

    private float lastClickTime = 0;
    private float clickCooldown = 0.3f;

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Battle01Scene")
        {
            enemyUnits.Clear();
            BattleCamera.Instance.SwitchToBattleView();

            SetupPlayer();
            SetupEnemies();

            if (playerUnit == null || enemyUnits.Count == 0) return;

            actionBar = FindObjectOfType<ActionBar>();
            if (actionBar == null) return;

            actionBar.ClearUnits();
            actionBar.RegisterUnit(playerUnit);
            for (int i = 0; i < enemyUnits.Count; i++)
            {
                actionBar.RegisterUnit(enemyUnits[i]);
            }
        }
    }

    void SetupPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null) return;

        playerUnit = player.GetComponent<PlayerBattleUnit>();
        if (playerUnit == null) playerUnit = player.AddComponent<PlayerBattleUnit>();

        // 应用保存的站位
        CharacterStats stats = playerUnit.GetStats();
        if (stats != null && stats.currentFormationIndex >= 0 && stats.currentFormationIndex < playerSpawnPoint.Length)
        {
            playerUnit.transform.position = playerSpawnPoint[stats.currentFormationIndex].position;
            currentPositionIndex = stats.currentFormationIndex;
        }
        else
        {
            playerUnit.transform.position = centerPosition.position;
            currentPositionIndex =5;
        }

        player.transform.rotation = centerPosition.rotation;

        playerUnit.SwitchToBattleMode();

        var movement = player.GetComponent<PlayerMovement>();
        if (movement != null) movement.enabled = false;
        var controller = player.GetComponent<PlayerController>();
        if (controller != null) controller.enabled = false;
        var navMovement = player.GetComponent<PlayerNavMovement>();
        if (navMovement != null) navMovement.enabled = false;

        CharacterData currentCharacter = Resources.Load<CharacterData>("CharacterData/PlayerData");
        if (currentCharacter == null) return;
        playerUnit.Initialized(currentCharacter, 1);

        // 重置动画触发器
        playerUnit.anim.ResetTrigger("Victory");
        playerUnit.anim.ResetTrigger("Action");
        playerUnit.anim.ResetTrigger("Cast");
        playerUnit.anim.ResetTrigger("Hit");
        playerUnit.anim.ResetTrigger("Defend");
        playerUnit.anim.ResetTrigger("Die");

        // 确保战斗层权重正确
        int battleLayerIndex = playerUnit.anim.GetLayerIndex("Battle");
        if (battleLayerIndex != -1)
            playerUnit.anim.SetLayerWeight(battleLayerIndex, 1f);

        // 强制播放战斗待机动画
        playerUnit.anim.Play("Idle", battleLayerIndex, 0f);
    }

    void SetupEnemies()
    {
        if (BattleData.enemyList == null || BattleData.enemyList.Count == 0) return;

        List<Transform> availablePoints = new List<Transform>(enemySpawnPoints);
        for (int i = 0; i < availablePoints.Count; i++)
        {
            int rand = UnityEngine.Random.Range(i, availablePoints.Count);
            Transform temp = availablePoints[i];
            availablePoints[i] = availablePoints[rand];
            availablePoints[rand] = temp;
        }

        for (int i = 0; i < BattleData.enemyList.Count; i++)
        {
            EnemyData enemyData = BattleData.enemyList[i];
            Transform spawnPoint = availablePoints[i];

            if (BattleData.isBoss)
            {
                // Boss 固定第一个站位点
                spawnPoint = enemySpawnPoints.Length > 0 ? enemySpawnPoints[0] : availablePoints[0];
            }
            else
            {
                spawnPoint = availablePoints[i];
            }

            GameObject prefab = enemyData.enemyPrefab != null ? enemyData.enemyPrefab : enemyPrefab;
            GameObject enemyObj = Instantiate(prefab, spawnPoint.position, spawnPoint.rotation);
            EnemyBattleUnit unit = enemyObj.GetComponent<EnemyBattleUnit>();
            if (unit == null) unit = enemyObj.AddComponent<EnemyBattleUnit>();

            int tempId = i + 10000;
            unit.monsterId = tempId;
            unit.originalMonsterId = BattleData.monsterId; 
            unit.Initialize(tempId, enemyData);

            var patrol = enemyObj.GetComponent<PatrolEnemy>();
            if (patrol != null) patrol.enabled = false;
            var agent = enemyObj.GetComponent<NavMeshAgent>();
            if (agent != null) agent.enabled = false;

            enemyUnits.Add(unit);
        }

        // 如果是 Boss 战，标记所有敌人为 Boss
        if (BattleData.isBoss)
        {
            foreach (var unit in enemyUnits)
            {
                unit.isBoss = true;
                unit.UpdateHpText();  // 重新刷新血量显示
            }
        }
    }
    // ========== 状态控制方法 ==========
    public void OpenCommandMenu()
    {
        isCommandMenuOpen = true;
        isSelectingTarget = false;
        pendingSkill = null;
        pendingItem = null;
    }

    public void CloseCommandMenu()
    {
        isCommandMenuOpen = false;
    }

    public void StartSelectingTarget(SkillData skill = null)
    {
        isSelectingTarget = true; //普攻和法术用的，有参数是技能，无参数是普攻
        pendingSkill = skill;
        CloseCommandMenu();
    }

    public void CancelSelectingTarget()
    {
        isSelectingTarget = false;
        pendingSkill = null;
        pendingItem = null;
        actionBar.ResetTrigger(playerUnit);
        BattleUI.Instance.ShowCommandMenuForUnit(playerUnit);
    }

    // 处理敌人点击（普攻/法术攻击/攻击物品）
    public void OnTargetSelected(EnemyBattleUnit target)
    {
        if (!isSelectingTarget) return;

        BattleUI.Instance.ClearPendingSkill();
        BattleUI.Instance.HideHint();

        isSelectingTarget = false;

        // ========== 物品优先 ==========
        if (pendingItem != null) {
            Debug.Log($"使用物品: {pendingItem.itemName}");

            BattleUnit finalTarget = null;
            switch (pendingItem.effect.target) {
                case 0:
                    finalTarget = playerUnit;
                    break;
                case 1:
                    finalTarget = target;
                    break;
                case 2:
                    finalTarget = null;
                    break;
            }

            StartCoroutine(UseItemCoroutine(pendingItem, finalTarget));
            pendingItem = null;
            CloseCommandMenu();
            return;
        }

        // ===========普攻/技能===================
        if (pendingSkill == null)
        {
            Debug.Log("执行普攻");
            playerUnit.ExecuteAttack(target);
        }
        else
        {
            Debug.Log($"执行法术: {pendingSkill.itemName}");
            actionBar.StartCast(playerUnit, pendingSkill, target);
            pendingSkill = null;
        }

        CloseCommandMenu();
        BattleUI.Instance.HideCommandMenu();
    }

    // 处理自己/队友点击（治疗物品/治疗技能）
    public void OnTargetSelected(PlayerBattleUnit target) {
        if (!isSelectingTarget) return;

        BattleUI.Instance.ClearPendingSkill();
        BattleUI.Instance.HideHint();

        isSelectingTarget = false;
        // 物品优先
        if (pendingItem != null)
        {
            StartCoroutine(UseItemCoroutine(pendingItem, target));
            pendingItem = null;
            CloseCommandMenu();
            BattleUI.Instance.HideCommandMenu();
            return;
        }
        // 技能（治疗自己/队友）
        if (pendingSkill != null)
        {
            actionBar.StartCast(playerUnit, pendingSkill, target);
            pendingSkill = null;
        }
        CloseCommandMenu();
        BattleUI.Instance.HideCommandMenu();
    }
    private IEnumerator UseItemCoroutine(ItemData item, BattleUnit target) {
        isExecuting = true;
        BattleUI.Instance?.HideCommandMenu();

        //特效
        if (item.effectPrefab != null) {
            Vector3 pos = target != null ? target.transform.position : playerUnit.transform.position;
            GameObject effect = Instantiate(item.effectPrefab, pos, Quaternion.identity);
            Destroy(effect, 1.5f);
        }

        yield return new WaitForSeconds(0.3f);

        switch (item.effect.effectType) {
            case EffectType.Heal:
                if (target is PlayerBattleUnit playerTarget)
                    playerTarget.Heal(item.effect.value);
                else if (target == null && item.effect.target == 2)
                    playerUnit.Heal(item.effect.value);
                break;
            case EffectType.Mana:
                if (target is PlayerBattleUnit playerTargetMana)
                    playerTargetMana.RestoreMana(item.effect.value);
                break;
            case EffectType.Damage:
                if (target is EnemyBattleUnit enemyTarget)
                    enemyTarget.TakeDamage(item.effect.value);
                break;
            default:
                Debug.Log($"未实现效果: {item.effect.effectType}");
                break;
        }

        // 消耗物品
        Inventory.Instance.RemoveItem(item, 1);

        isExecuting = false;
        actionBar.ResetUnitProgress(playerUnit);
        CheckBattleEnd();
    }
    public void InterruptCast(BattleUnit unit)
    {
        if (actionBar != null)
            actionBar.InterruptCast(unit);
    }
    // ========== 玩家指令回调 ==========
    public void OnPlayerReachTurn(PlayerBattleUnit player)
    {
        player.ClearDefense();

        OpenCommandMenu();
        BattleUI.Instance.ShowCommandMenuForUnit(player);
    }

    public void OnPlayerAction(ActionType action)
    {
        if (!isInBattle) return;

        switch (action)
        {
            case ActionType.Attack:
                StartSelectingTarget();
                BattleUI.Instance?.ShowHint("点击要攻击的敌人");
                break;
            case ActionType.Skill:
                BattleUI.Instance.ShowSkillMenu();
                break;
            case ActionType.Item:
                BattleUI.Instance.ShowItemMenu();
                break;
            case ActionType.Defend:
                playerUnit.ExecuteDefend();
                CloseCommandMenu();
                BattleUI.Instance.HideCommandMenu();
                break;
            case ActionType.Escape:
                PlayerEscape();
                break;
            case ActionType.QiLi:
                PlayerQiLi();
                CloseCommandMenu();
                BattleUI.Instance.HideCommandMenu();
                actionBar.ResetUnitProgress(playerUnit);
                break;
            case ActionType.ChangePosition:
                BattleUI.Instance.ShowFormationMenu();
                break;
        }
    }

    public void OnSkillSelected(SkillData skill)
    {
        if (playerUnit != null)
        {
            var stats = playerUnit.GetStats();
            if (stats != null && stats.CurrentMp < skill.mpCost)
            {
                BattleUI.Instance.ShowHint("MP不足");
                return; 
            }
        }

        pendingSkill = skill;
        isSelectingTarget = true;

        if (skill.target == SkillTarget.SingleEnemy ||
            skill.target == SkillTarget.SingleAlly ||
            skill.target == SkillTarget.Self)
        {
            BattleUI.Instance.ShowHint("");
            BattleUI.Instance.StartTargetSelection(skill);
        }
        else
        {
            CloseCommandMenu();
            actionBar.StartCast(playerUnit, skill, null);
            pendingSkill = null;  // 全体技能不需要，清空
            isSelectingTarget = false;
        }
    }

    public void OnItemSelected(ItemData item) {
        if (item == null) return;

        pendingItem = item;
        isSelectingTarget = true;
        CloseCommandMenu();

        if (item.effect.target == 2)
        {
            StartCoroutine(UseItemCoroutine(item, null));
            pendingItem = null;
            isSelectingTarget = false;
            CloseCommandMenu();
            BattleUI.Instance.HideCommandMenu();
        }
        else
        {
            BattleUI.Instance.ShowHint("");
            BattleUI.Instance.StartTargetSelectionForItem(item);
        }
    }
    public void OnEnemyClicked(EnemyBattleUnit enemy)
    {
        if (Time.time - lastClickTime < clickCooldown) return;
        lastClickTime = Time.time;
        OnTargetSelected(enemy);
        BattleUI.Instance?.HideHint();
    }
    // ========== 五灵换位 ==========
    public void ShowFormation() {
        if (formationCircleInstance == null && formationCirclePrefab != null)
        {
            formationCircleInstance = Instantiate(formationCirclePrefab, centerPosition.position, Quaternion.identity);

            // 强制设置 Transform
            formationCircleInstance.transform.position = new Vector3(0, 0.1f, 0);
            formationCircleInstance.transform.rotation = Quaternion.Euler(90, 0, 0);
            formationCircleInstance.transform.localScale = new Vector3(0.9f, 0.9f, 0.9f);
        }
        else if (formationCircleInstance != null) {
            formationCircleInstance.transform.position = new Vector3(0, 0.1f, 0);
            formationCircleInstance.transform.rotation = Quaternion.Euler(90, 0, 0);
            formationCircleInstance.transform.localScale = new Vector3(0.9f, 0.9f, 0.9f);
            formationCircleInstance.SetActive(true);
        }
    }

    public void HideFormation() {
        if (formationCircleInstance != null)
            formationCircleInstance.SetActive(false);
    }

    public void MovePlayerToPosition(int index)
    {
        if (index < 0 || index >= playerSpawnPoint.Length) return;

        playerUnit.transform.position = playerSpawnPoint[index].position;
        currentPositionIndex = index;

        CharacterStats stats = playerUnit.GetStats();
        if (stats != null) stats.currentFormationIndex = index;

        actionBar.ResetUnitProgress(playerUnit);

        CloseCommandMenu();

        BattleUI.Instance.formationPanel.SetActive(false);
        BattleUI.Instance.HideCommandMenu();
        BattleUI.Instance.ClearPendingSkill();
        BattleUI.Instance.HideHint();
        BattleUI.Instance.ClearAllHighlights();
        HideFormation();
    }
    public void MovePlayerToCenter()
    {
        playerUnit.transform.position = centerPosition.position;
        currentPositionIndex = 5;

        CharacterStats stats = playerUnit.GetStats();
        if (stats != null)
            stats.currentFormationIndex = 5;


        actionBar.ResetUnitProgress(playerUnit);

        // 关闭所有菜单和选目标状态
        CloseCommandMenu();
        BattleUI.Instance.HideCommandMenu();
        BattleUI.Instance.formationPanel.SetActive(false);
        BattleUI.Instance.ClearPendingSkill();
        BattleUI.Instance.HideHint();
        BattleUI.Instance.ClearAllHighlights();
        HideFormation();
    }

    // ========== 敌人行动 ==========
    public void OnEnemyReachTurn(EnemyBattleUnit enemy)
    {
        StartCoroutine(ExecuteEnemyAction(enemy));
    }

    private IEnumerator ExecuteEnemyAction(EnemyBattleUnit enemy)
    {
        if (enemy == null || !enemy.IsAlive) yield break;
        enemy.PlayAttackAnimation();
        yield return new WaitForSeconds(0.5f);
        if (playerUnit != null && playerUnit.IsAlive)
        {
            int damage = enemy.GetAttackPower();
            playerUnit.TakeDamage(damage);
        }
        yield return new WaitForSeconds(0.5f);
        CheckBattleEnd();

        // 行动完全结束后才重置
        if (actionBar != null)
        {
            actionBar.ResetUnitProgress(enemy);  
        }
    }

    // ========== 法术 ==========
    public IEnumerator CastSkillCoroutine(BattleUnit caster, SkillData skill, BattleUnit target)
    {
        isExecuting = true;
        BattleUI.Instance?.HideCommandMenu();

        if (caster is PlayerBattleUnit playerCas)
        {
            var stats = playerCas.GetStats();
            if (stats.CurrentMp < skill.mpCost)
            {
                BattleUI.Instance.ShowHint("MP不足");
                isExecuting = false;
                actionBar.ResetTrigger(playerUnit);
                OpenCommandMenu();
                BattleUI.Instance.ShowCommandMenuForUnit(playerUnit);
                yield break;
            }
            stats.CurrentMp -= skill.mpCost;
        }

        if (caster is PlayerBattleUnit) playerUnit.PlayCastAnimation();
        else if (caster is EnemyBattleUnit enemyCas) enemyCas.PlayCastAnimation();

        // ========== 播放技能特效 ==========
        if (skill.effectPrefab != null)
        {
            GameObject effect = null;

            // 根据目标类型决定特效位置
            if (skill.target == SkillTarget.SingleEnemy && target != null)
            {
                // 单体敌人，特效挂在敌人身上
                effect = Instantiate(skill.effectPrefab, target.transform.position, Quaternion.identity);
            }
            else if (skill.target == SkillTarget.AllEnemies)
            {
                // 全体敌人，可以在每个敌人身上播放，或者播放一个中心特效
                if (enemyUnits.Count > 0)
                {
                    Vector3 effectPos;
                    Quaternion effectRot;
                    if (caster is PlayerBattleUnit)
                    {
                        effectPos = new Vector3(0.5f, 0, 7.2f);  // 玩家的点
                        effectRot = Quaternion.Euler(0, -180, 0);
                    }
                    else {
                        effectPos = new Vector3(0, 0, 0);  // 玩家的点
                        effectRot = Quaternion.Euler(0, 0, 0);
                    }

                    effect = Instantiate(skill.effectPrefab, effectPos, effectRot);
                }
            }
            else if (skill.target == SkillTarget.Self && caster != null)
            {
                effect = Instantiate(skill.effectPrefab, caster.transform.position, Quaternion.identity);
            }

            if (effect != null)
            {
                Destroy(effect, 1.2f);  // 根据特效时长调整
            }
        }

        yield return new WaitForSeconds(1.2f);
        switch (skill.target)
        {
            case SkillTarget.SingleEnemy:
                if (caster is PlayerBattleUnit && target is EnemyBattleUnit enemyTarget)
                {
                    enemyTarget.InterruptCast();
                    enemyTarget.TakeDamage(CalculateSkillDamage(skill, enemyTarget, caster));
                }
                else if (caster is EnemyBattleUnit && target is PlayerBattleUnit playerTarget) {
                    playerTarget.InterruptCast();
                    playerTarget.TakeDamage(CalculateSkillDamage(skill, null, caster));
                }
                break;
            case SkillTarget.AllEnemies:
                if (caster is PlayerBattleUnit)
                {
                    foreach (var enemy in enemyUnits)
                        if (enemy.IsAlive)
                        {
                            enemy.InterruptCast();
                            enemy.TakeDamage(CalculateSkillDamage(skill, enemy, caster));
                        }
                }
                else if (caster is EnemyBattleUnit && playerUnit != null)
                    playerUnit.TakeDamage(CalculateSkillDamage(skill, null, caster));
                break;
        }
        if (caster is PlayerBattleUnit playerCaster2)
        {
            playerCaster2.GetStats().UseSkill(skill);
        }
        if (caster is PlayerBattleUnit playerCaster)
        {
            actionBar.ResetUnitProgress(playerCaster);
        }
        if (caster is EnemyBattleUnit enemyCaster)
        {
            enemyCaster.IsCasting = false;
            actionBar.ResetUnitProgress(enemyCaster);
        }

        isExecuting = false;
        CheckBattleEnd();
    }

    private int CalculateSkillDamage(SkillData skill, EnemyBattleUnit target, BattleUnit caster)
    {
        return Mathf.FloorToInt(skill.baseDamage);
    }

    // ========== 其他指令 ==========
    void PlayerEscape()
    {
        // 计算逃跑成功率
        float successRate = 0.2f;
        if (Random.value < successRate)
        {
            Debug.Log("逃跑成功！");
            // 逃跑成功：战斗结束，无奖励，但怪物死亡（从大地图消失）
            EndBattleAsEscape();
        }
        else {
            Debug.Log("逃跑失败！");

            // 重置玩家位置到中心
            playerUnit.transform.position = centerPosition.position;
            currentPositionIndex = 5;

            // 逃跑失败：清除选目标状态，重置行动条，让玩家继续战斗
            CloseCommandMenu();
            BattleUI.Instance.HideCommandMenu();
            BattleUI.Instance.ClearPendingSkill();
            BattleUI.Instance.HideHint();

            // 重置行动条，让玩家重新开始（或者只是继续）
            actionBar.ResetUnitProgress(playerUnit);
        }

        if (BattleData.isBoss) {
            BattleUI.Instance.ShowHint("无法逃跑！");
            return;
        }
    }
    void PlayerQiLi() { Debug.Log("气力技能待实现"); }

    // ========== 战斗结束 ==========
    public bool CheckBattleEnd()
    {
        bool playerDead = playerUnit == null || !playerUnit.IsAlive;
        bool allEnemiesDead = true;
        foreach (var enemy in enemyUnits)
            if (enemy != null && enemy.IsAlive) { allEnemiesDead = false; break; }
        if (playerDead || allEnemiesDead)
        {
            BattleUI.Instance?.HideAllBattleUI();

            EndBattle(allEnemiesDead);
            return true;
        }
        return false;
    }

    public void EndBattle(bool isVictory)
    {
        if (!isInBattle) return;
        isInBattle = false;

        if (isVictory)
        {
            InventoryUI inventoryUI = FindObjectOfType<InventoryUI>();
            if (inventoryUI != null)
            {
                inventoryUI.RefreshAll();
            }

            int totalExp = 0, totalGold = 0;
            foreach (var enemy in enemyUnits)
            {
                if (enemy != null && enemy.data != null)
                {
                    totalExp += enemy.data.expReward;
                    totalGold += enemy.data.goldReward;
                    if (enemy.data.dropItem != null && Random.value <= enemy.data.dropRate)
                    {
                        int amount = Random.Range(enemy.data.dropAmountMin, enemy.data.dropAmountMax + 1);
                        Inventory.Instance.AddItem(enemy.data.dropItem, amount);
                        BattleUI.Instance.AddDropReward($"获得 {enemy.data.dropItem.itemName} ×{amount}");
                    }
                }
            }
            StartCoroutine(VictorySequence(totalExp, totalGold));
        }
        else
        {
            BattleData.Clear();
            foreach (var enemy in enemyUnits) if (enemy != null) Destroy(enemy.gameObject);
            enemyUnits.Clear();
            BattleUI.Instance?.ShowGameOver();
        }
    }

    private IEnumerator VictorySequence(int totalExp, int totalGold)
    {
        BattleUI.Instance?.HideAllBattleUI();

        yield return new WaitForSeconds(2f);
        if (actionBar != null) actionBar.gameObject.SetActive(false);
        BattleCamera.Instance.SetVictoryViewTarget(playerUnit.transform);
        yield return StartCoroutine(BattleCamera.Instance.SwitchToVictoryView(playerUnit.transform));
        playerUnit.PlayVictoryAnimation();
        yield return new WaitForSeconds(2f);

        playerUnit.anim.Rebind();
        playerUnit.anim.Update(0f);

        CharacterStats playerStats = playerUnit?.GetStats();
        BattleUI.Instance.ShowBattleResult(playerStats, totalExp, totalGold, () =>
        {
            if (playerStats != null)
            {
                playerStats.AddExp(totalExp);
                playerStats.AddGold(totalGold);
            }
            string returnScene = BattleData.currentBattleFieldScene;
            if (BattleData.isBossBattle && !string.IsNullOrEmpty(BattleData.bossSceneName))
            {
                returnScene = BattleData.bossSceneName;
            }

            if (string.IsNullOrEmpty(returnScene))
            {
                returnScene = PlayerPrefs.GetString("LastScene");
            }

            GameManager.Instance.KillMonster(BattleData.triggerMonsterId, returnScene);

            // 清理 Boss 标志
            BattleData.isBossBattle = false;
            BattleData.bossSceneName = "";
            BattleData.isBoss = false;

            foreach (var enemy in enemyUnits) if (enemy != null) Destroy(enemy.gameObject);
            enemyUnits.Clear();

            if (playerUnit != null)
            {
                playerUnit.SwitchToFieldMode();
                GameObject player = playerUnit.gameObject;
                var movement = player.GetComponent<PlayerMovement>();
                if (movement != null) movement.enabled = true;
                var controller = player.GetComponent<PlayerController>();
                if (controller != null) controller.enabled = true;
                var navMovement = player.GetComponent<PlayerNavMovement>();
                if (navMovement != null) navMovement.enabled = true;
                var agent = player.GetComponent<NavMeshAgent>();
                if (agent != null) agent.enabled = true;
            }
            BattleData.isBoss = false;
            LoadingScreen.Instance.LoadScene(returnScene, () =>
            {
               
            });
        });
    }


    public void EndBattleAsEscape()
    {
        if (!isInBattle) return;
        isInBattle = false;

        Debug.Log($"逃跑成功！怪物ID: {BattleData.triggerMonsterId}");

        string lastScene = PlayerPrefs.GetString("LastScene");

        // 用原始怪物 ID 删除（取第一个敌人的原始 ID）
        if (enemyUnits.Count > 0 && enemyUnits[0].originalMonsterId != 0)
        {
            Debug.Log($"逃跑：删除原始怪物 ID {enemyUnits[0].originalMonsterId}");
            GameManager.Instance.KillMonster(enemyUnits[0].originalMonsterId,lastScene);
        }

        foreach (var enemy in enemyUnits) if (enemy != null) Destroy(enemy.gameObject);
        enemyUnits.Clear();

        BattleData.hasSavedPosition = true;

        if (playerUnit != null)
        {
            playerUnit.SwitchToFieldMode();
            GameObject player = playerUnit.gameObject;
            var movement = player.GetComponent<PlayerMovement>();
            if (movement != null) movement.enabled = true;
            var controller = player.GetComponent<PlayerController>();
            if (controller != null) controller.enabled = true;
            var navMovement = player.GetComponent<PlayerNavMovement>();
            if (navMovement != null) navMovement.enabled = true;
            var agent = player.GetComponent<NavMeshAgent>();
            if (agent != null) agent.enabled = true;
        }
        BattleData.isBoss = false;
        LoadingScreen.Instance.LoadScene(lastScene, () =>
        {
            if (BattleData.hasSavedPosition)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    player.transform.position = BattleData.playerPosition;
                    Debug.Log($"恢复玩家位置到：{BattleData.playerPosition}");
                    BattleData.hasSavedPosition = false;
                }
            }
        });
    }
}