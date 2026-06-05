using Battle;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BattleUI : MonoBehaviour
{
    public static BattleUI Instance { get; private set; }

    [Header("法术界面")]
    public GameObject skillPanelPrefab;
    public GameObject itemPanelPrefab;
    public GameObject skillButtonPrefab;

    [Header("结算界面")]
    public GameObject resultPanel;
    public Image titleText;
    public Image rewardImage;

    [Header("人物面板")]
    public Text characterNameText;
    public Text characterLevelText;
    public Text expGainText;

    [Header("玩家状态栏")]
    public GameObject playerStatusPanel;
    public Slider hpSlider;
    public Slider mpSlider;
    public Slider qiliSlider;
    public Text hpText;
    public Text mpText;
    public Text qiliText;

    [Header("奖励文字")]
    public Text goldText;
    public Text itemText;

    private List<string> pendingRewards = new List<string>();
    private int currentRewardIndex = 0;

    [Header("指令面板")]
    public GameObject commandMenuPanel;
    public Text hintText;
    public Button attackButton;
    public Button skillButton;
    public Button itemButton;
    public Button defendButton;
    public Button escapeButton;
    public Button changePositionButton;
    public Button qiliButton;

    public GameObject gameOverPanel;

    private int pendingExp = 0;
    private int pendingGold = 0;

    private int step = 0;
    private System.Action OnComplete;
    private CharacterStats playerStats;

    private SkillData pendingSkill;
    private ItemData pendingItem;

    private ActionBar actionBar;

    private BattleUnit currentActingUnit;

    private GameObject currentSkillPanel; 
    private GameObject currentItemPanel;
    private RectTransform skillListContainer;
    private RectTransform itemListContainer;

    [Header("站位界面")]
    public GameObject formationPanel;        
    public Button centerButton;                
    public Button[] elementButtons;

    private bool isProcessing = false; //防双击
    private bool isWaitingForTarget = false;
    public bool IsWaitingForAttack => isWaitingForTarget;
    public bool IsWaitingForSkill => pendingSkill != null;
    public SkillData GetPendingSkill() => pendingSkill;
    public ItemData GetPendingItem() => pendingItem;
    public BattleUnit GetCurrentActingUnit() => currentActingUnit;

    public void ClearPendingSkill()
    {
        pendingSkill = null;
        pendingItem = null;
        isWaitingForTarget = false;
        HideHint();
        ClearAllHighlights();
    }

    public void AddDropReward(string message) => pendingRewards.Add(message);

    public void ShowBattleResult(CharacterStats stats, int totalExp, int totalGold, System.Action callback)
    {
        if (actionBar != null) actionBar.gameObject.SetActive(false);
        playerStats = stats;
        pendingExp = totalExp;
        pendingGold = totalGold;
        OnComplete = callback;
        step = 0;
        currentRewardIndex = 0;
        resultPanel.SetActive(true);
        UpdateCharacterPanel();
        titleText.gameObject.SetActive(true);
        expGainText.gameObject.SetActive(false);
        rewardImage.gameObject.SetActive(false);
    }
    private void UpdateCharacterPanel()
    {
        if (playerStats == null) return;
        characterLevelText.text = $"Lv.{playerStats.CurrentLevel}";
    }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        actionBar = FindObjectOfType<ActionBar>();
        commandMenuPanel.SetActive(false);
        hintText.gameObject.SetActive(false);

        if (attackButton != null) attackButton.onClick.AddListener(OnAttackClicked);
        if (skillButton != null) skillButton.onClick.AddListener(OnSkillClicked);
        if (itemButton != null) itemButton.onClick.AddListener(() => OnCommandSelected(ActionType.Item));
        if (defendButton != null) defendButton.onClick.AddListener(() => OnCommandSelected(ActionType.Defend));
        if (escapeButton != null) escapeButton.onClick.AddListener(() => OnCommandSelected(ActionType.Escape));
        if (changePositionButton != null) changePositionButton.onClick.AddListener(() => OnCommandSelected(ActionType.ChangePosition));
        if (qiliButton != null) qiliButton.onClick.AddListener(() => OnCommandSelected(ActionType.QiLi));

        if (skillListContainer != null)
        {
            SetContentRect(skillListContainer);
        }
        if (itemListContainer != null)
        {
            SetContentRect(itemListContainer);
        }

        if (formationPanel != null) formationPanel.SetActive(false);

        if(centerButton != null) 
            centerButton.onClick.AddListener(() => {
            BattleManager.Instance.MovePlayerToCenter();
        });
        for (int i = 0; i < elementButtons.Length; i++)
        {
            int index = i;
            elementButtons[i].onClick.AddListener(() => {
                BattleManager.Instance.MovePlayerToPosition(index);
            });
        }
    }
    private void SetContentRect(RectTransform content)
    {
        content.anchorMin = new Vector2(0, 1);
        content.anchorMax = new Vector2(1, 1);
        content.pivot = new Vector2(0.5f, 1);
        content.anchoredPosition = Vector2.zero;
    }

    private void Update()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        var playerUnit = player?.GetComponent<PlayerBattleUnit>();
        if (playerUnit != null && BattleManager.Instance.isInBattle) {
            var stats = playerUnit.GetStats();
            if (stats != null)
            {
                hpSlider.value = (float)stats.CurrentHp / stats.GetMaxHp();
                mpSlider.value = (float)stats.CurrentMp / stats.GetMaxMp();
                qiliSlider.value = (float)stats.CurrentQiLi / stats.GetMaxQiLi();
                hpText.text = $"{stats.CurrentHp}";
                mpText.text = $"{stats.CurrentMp}";
                qiliText.text = $"{stats.CurrentQiLi}";
            }
        }

        if (resultPanel != null && resultPanel.activeSelf && Input.GetMouseButtonDown(0))
        {
            NextStep();
            return;
        }

        // 物品面板打开时，右键关闭
        if (currentItemPanel != null && currentItemPanel.activeSelf && Input.GetMouseButtonDown(1))
        {
            currentItemPanel.SetActive(false);
            ShowCommandMenuForUnit(currentActingUnit);
            return;
        }

        // 技能面板打开时，右键关闭
        if (currentSkillPanel != null && currentSkillPanel.activeSelf && Input.GetMouseButtonDown(1))
        {
            currentSkillPanel.SetActive(false);
            ShowCommandMenuForUnit(currentActingUnit);
            return;
        }

        // 判断是否处于选目标状态（技能或物品）
        bool isSelecting = (pendingSkill != null) || (pendingItem != null) || isWaitingForTarget;

        if (isSelecting)
        {
            ClearAllHighlights();
            foreach (var enemy in BattleManager.Instance.enemyUnits)
                enemy.SetHpTextVisible(false);


            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {
                var enemy = hit.collider.GetComponent<EnemyBattleUnit>();
                var ally = hit.collider.GetComponent<PlayerBattleUnit>();

                bool canTargetEnemy = false;
                bool canTargetAlly = false;

                if (pendingSkill != null)
                {
                    canTargetEnemy = (pendingSkill.target == SkillTarget.SingleEnemy || pendingSkill.target == SkillTarget.AllEnemies);
                    canTargetAlly = (pendingSkill.target == SkillTarget.SingleAlly || pendingSkill.target == SkillTarget.Self);
                }
                else if (pendingItem != null)
                {
                    canTargetEnemy = (pendingItem.effect.target == 1);  // 1=单体敌人
                    canTargetAlly = (pendingItem.effect.target == 0);  // 0=自己
                }
                else {
                    canTargetEnemy = true;
                    canTargetAlly = false;
                }

                if (enemy != null && canTargetEnemy)
                {
                    actionBar.SetHighlight(enemy, true);
                    enemy.SetHpTextVisible(true);
                }
                else if (ally != null && canTargetAlly)
                {
                    actionBar.SetHighlight(ally, true);
                }
            }

            if (Input.GetMouseButtonDown(1))
            { 
                CancelSelection();
            }
        }
    }

    public void ClearAllHighlights()
    {
        foreach (var enemy in BattleManager.Instance.enemyUnits)
            actionBar.SetHighlight(enemy, false);
        if (BattleManager.Instance.playerUnit != null)
            actionBar.SetHighlight(BattleManager.Instance.playerUnit, false);
    }

    private void CancelSelection()
    {
        if (currentSkillPanel != null) currentSkillPanel.SetActive(false);
        pendingSkill = null;
        pendingItem = null;
        isWaitingForTarget = false;
        HideHint();
        ClearAllHighlights();

        BattleManager.Instance.CancelSelectingTarget();

        if (currentActingUnit != null)
            ShowCommandMenuForUnit(currentActingUnit);
    }

    private void NextStep()
    {
        if (isProcessing) return;
        isProcessing = true;

        switch (step)
        {
            case 0:
                titleText.gameObject.SetActive(false);
                ShowExpGain();
                step++;
                break;
            case 1:
                expGainText.gameObject.SetActive(false);
                ShowGoldReward();
                step++;
                break;
            case 2:
                if (currentRewardIndex < pendingRewards.Count) ShowNextDropReward();
                else step++;
                break;
            case 3:
                resultPanel.SetActive(false);
                var callback = OnComplete;
                OnComplete = null;  
                callback?.Invoke();
                break;
            default:
                resultPanel.SetActive(false);
                var defaultCallback = OnComplete;
                OnComplete = null;
                defaultCallback?.Invoke();
                break;
        }

        isProcessing = false;
    }

    private void ShowExpGain()
    {
        if (pendingExp > 0) StartCoroutine(AnimateExpGain(pendingExp));
        else NextStep();
    }
    private IEnumerator AnimateExpGain(int targetExp)
    {
        expGainText.gameObject.SetActive(true);
        int displayedExp = 0;
        float duration = 0.5f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            displayedExp = Mathf.FloorToInt(targetExp * t);
            expGainText.text = $"{displayedExp}";
            yield return null;
        }
        expGainText.text = $"{targetExp}";
        UpdateCharacterPanel();
        yield return new WaitForSeconds(0.3f);
    }

    private void ShowGoldReward()
    {
        if (pendingGold > 0)
        {
            rewardImage.gameObject.SetActive(true);
            goldText.gameObject.SetActive(true);
            goldText.text = $"获得 {pendingGold} 金币";
            if (itemText != null) itemText.gameObject.SetActive(false);
        }
    }

    private void ShowNextDropReward()
    {
        goldText.gameObject.SetActive(false);
        itemText.text = pendingRewards[currentRewardIndex];
        rewardImage.gameObject.SetActive(true);
        itemText.gameObject.SetActive(true);
        currentRewardIndex++;
    }

    private void OnAttackClicked()
    {
        HideCommandMenu();
        ShowHint("");
        StartTargetSelection(null);
        StartTargetSelectionForItem(null);
        BattleManager.Instance.OnPlayerAction(ActionType.Attack);
    }

    private void OnSkillClicked()
    {
        HideCommandMenu();
        ShowSkillMenu();
    }

    public void ShowSkillMenu()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        var container = player?.GetComponent<PlayerStatsContainer>();
        var stats = container?.stats;

        if (stats == null || stats.learnedSkills.Count == 0)
        {
            ShowHint("没有法术");
            return;
        }

        if (currentSkillPanel == null)
        {
            if (skillPanelPrefab == null) return;

            currentSkillPanel = Instantiate(skillPanelPrefab);
            Canvas mainCanvas = FindObjectOfType<Canvas>();
            if (mainCanvas != null) currentSkillPanel.transform.SetParent(mainCanvas.transform, false);
            skillListContainer = currentSkillPanel.GetComponentInChildren<ScrollRect>()?.content;
            if (skillListContainer == null) return;
        }

        VerticalLayoutGroup layout = skillListContainer.GetComponent<VerticalLayoutGroup>();
        if (layout == null) {
            layout = skillListContainer.gameObject.AddComponent<VerticalLayoutGroup>();
        }
        layout.childAlignment = TextAnchor.UpperLeft;
        layout.spacing = 0;
        layout.padding = new RectOffset(0, 0, 0, 0);
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        ContentSizeFitter fitter = skillListContainer.GetComponent<ContentSizeFitter>();
        if (fitter == null)
        {
            fitter = skillListContainer.gameObject.AddComponent<ContentSizeFitter>();
        }
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        currentSkillPanel.SetActive(true);

        foreach (Transform child in skillListContainer)
            Destroy(child.gameObject);

        //
        int currentMp = stats.CurrentMp;

        foreach (var skill in stats.learnedSkills)
        {
            GameObject btnObj = new GameObject("SkillButton");
            btnObj.transform.SetParent(skillListContainer, false);
            Button btn = btnObj.AddComponent<Button>();
            btn.targetGraphic = null;
            Image bg = btnObj.AddComponent<Image>();
            bg.color = new Color(0.45f, 0.66f, 0.72f, 1f);
            RectTransform rect = btnObj.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(220, 25);

            GameObject nameObj = new GameObject("SkillNameText");
            nameObj.transform.SetParent(btnObj.transform, false);
            Text nameText = nameObj.AddComponent<Text>();
            nameText.text = skill.itemName;
            nameText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            nameText.fontSize = 18;
            nameText.color = Color.white;
            nameText.alignment = TextAnchor.MiddleLeft;
            RectTransform nameRect = nameObj.GetComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0, 0);
            nameRect.anchorMax = new Vector2(0.6f, 1);
            nameRect.offsetMin = new Vector2(10, 0);
            nameRect.offsetMax = new Vector2(0, 0);

            GameObject mpObj = new GameObject("MPCostText");
            mpObj.transform.SetParent(btnObj.transform, false);
            Text mpText = mpObj.AddComponent<Text>();
            mpText.text = skill.mpCost.ToString();
            mpText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            mpText.fontSize = 18;
            mpText.color = Color.white;
            mpText.alignment = TextAnchor.MiddleRight;
            RectTransform mpRect = mpObj.GetComponent<RectTransform>();
            mpRect.anchorMin = new Vector2(0.4f, 0);
            mpRect.anchorMax = new Vector2(1, 1);
            mpRect.offsetMin = new Vector2(0, 0);
            mpRect.offsetMax = new Vector2(-30, 0);

            bool canUse = currentMp >= skill.mpCost;
            btn.interactable = canUse;

            if (!canUse)
            {
                nameText.color = Color.gray;
                mpText.color = Color.gray;
            }
            else
            {
                nameText.color = Color.white;
                mpText.color = Color.white;
            }


            SkillData capturedSkill = skill;
            btn.onClick.AddListener(() => {
                if (!canUse) return;
                if (currentSkillPanel != null) currentSkillPanel.SetActive(false);
                BattleManager.Instance.OnSkillSelected(capturedSkill);
            });
        }
    }
    public void StartTargetSelection(SkillData skill)
    {
        pendingSkill = skill;
        isWaitingForTarget = true;

        if (skill == null) 
            ShowHint("选择要施法的敌人");
    }

    public void ShowItemMenu()
    {
        List<ItemData> consumableItems = Inventory.Instance.GetItemsByType(ItemType.Consumable);

        if (consumableItems == null || consumableItems.Count == 0)
        {
            ShowHint("没有可用物品");
            return;
        }

        if (currentItemPanel == null)
        {
            if (itemPanelPrefab == null)
            {
                Debug.LogError("itemPanelPrefab 未拖拽赋值！");
                return;
            }

            currentItemPanel = Instantiate(itemPanelPrefab);
            Canvas mainCanvas = FindObjectOfType<Canvas>();
            if (mainCanvas != null) currentItemPanel.transform.SetParent(mainCanvas.transform, false);
            itemListContainer = currentItemPanel.GetComponentInChildren<ScrollRect>()?.content;
            if (itemListContainer == null) return;
        }

        VerticalLayoutGroup layout = itemListContainer.GetComponent<VerticalLayoutGroup>();
        if (layout == null)
        {
            layout = itemListContainer.gameObject.AddComponent<VerticalLayoutGroup>();
        }
        layout.childAlignment = TextAnchor.UpperLeft;
        layout.spacing = 0;
        layout.padding = new RectOffset(0, 0, 0, 0);
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        ContentSizeFitter fitter = itemListContainer.GetComponent<ContentSizeFitter>();
        if (fitter == null)
        {
            fitter = itemListContainer.gameObject.AddComponent<ContentSizeFitter>();
        }
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        currentItemPanel.SetActive(true);

        foreach (Transform child in itemListContainer)
            Destroy(child.gameObject);

        foreach (var item in consumableItems)
        {
            int itemCount = Inventory.Instance.GetItemCount(item);
            bool canUse = itemCount > 0;

            GameObject btnObj = new GameObject("ItemButton");
            btnObj.transform.SetParent(itemListContainer, false);

            Button btn = btnObj.AddComponent<Button>();
            btn.targetGraphic = null;
            btn.interactable = canUse;  // 数量为0时禁用按钮

            Image bg = btnObj.AddComponent<Image>();
            bg.color = new Color(0.45f, 0.66f, 0.72f, 1f);

            RectTransform rect = btnObj.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(220, 25);

            GameObject nameObj = new GameObject("ItemNameText");
            nameObj.transform.SetParent(btnObj.transform, false);
            Text nameText = nameObj.AddComponent<Text>();
            nameText.text = item.itemName;
            nameText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            nameText.fontSize = 18;
            nameText.color = Color.white;
            nameText.alignment = TextAnchor.MiddleLeft;

            // 数量为0时文字变灰
            if (!canUse)
            {
                nameText.color = Color.gray;
            }
            else
            {
                nameText.color = Color.white;
            }

            RectTransform nameRect = nameObj.GetComponent<RectTransform>();
            nameRect.anchorMin = new Vector2(0, 0);
            nameRect.anchorMax = new Vector2(0.6f, 1);
            nameRect.offsetMin = new Vector2(10, 0);
            nameRect.offsetMax = new Vector2(0, 0);

            GameObject countObj = new GameObject("ItemCountText");
            countObj.transform.SetParent(btnObj.transform, false);
            Text countText = countObj.AddComponent<Text>();
            countText.text = $"x{itemCount}";
            countText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            countText.fontSize = 18;
            countText.color = Color.white;
            countText.alignment = TextAnchor.MiddleRight;

            if (!canUse)
            {
                countText.color = Color.gray;
            }
            else
            {
                countText.color = Color.white;
            }

            RectTransform countRect = countObj.GetComponent<RectTransform>();
            countRect.anchorMin = new Vector2(0.4f, 0);
            countRect.anchorMax = new Vector2(1, 1);
            countRect.offsetMin = new Vector2(0, 0);
            countRect.offsetMax = new Vector2(-30, 0);

            ItemData capturedItem = item;
            btn.onClick.AddListener(() =>
            {
                if (!canUse) return; 
                if (currentItemPanel != null) currentItemPanel.SetActive(false);
                BattleManager.Instance.OnItemSelected(capturedItem);
            });
        }
    }

    public void ShowFormationMenu() {
        ClearPendingSkill();
        HideHint();
        ClearAllHighlights();
        HideCommandMenu();

        BattleManager.Instance.ShowFormation();

        formationPanel.SetActive(true);
    }
    public void HideFormationMenu()
    {
        formationPanel.SetActive(false);

        BattleManager.Instance.HideFormation();

        if (currentActingUnit != null)
            ShowCommandMenuForUnit(currentActingUnit);
    }

    public void StartTargetSelectionForItem(ItemData item) {
        pendingItem = item;
        pendingSkill = null;
        isWaitingForTarget = true;

        if (item == null)
            ShowHint("选择要施法的敌人");
    }

    private void OnCommandSelected(ActionType action)
    {
        HideCommandMenu();
        BattleManager.Instance?.OnPlayerAction(action);
    }

    public void ShowCommandMenuForUnit(BattleUnit unit)
    {
        currentActingUnit = unit;
        HideHint();
        commandMenuPanel.SetActive(true);
    }

    public void ShowHint(string message)
    {
        if (hintText == null) return;
        hintText.text = message;
        hintText.gameObject.SetActive(true);
    }

    public void HideHint()
    {
        if (hintText == null) return;
        hintText.gameObject.SetActive(false);
    }

    public void HideCommandMenu()
    {
        if (commandMenuPanel != null) commandMenuPanel.SetActive(false);
    }

    private Coroutine gameOverCoroutine;
    public void ShowGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            commandMenuPanel.SetActive(false);
        }
        if (gameOverCoroutine != null) StopCoroutine(gameOverCoroutine);
        gameOverCoroutine = StartCoroutine(LoadMainMenu());
    }

    IEnumerator LoadMainMenu()
    {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene("MainMenuScene");
    }

    public void HideAllBattleUI() {
        if (commandMenuPanel != null) commandMenuPanel.SetActive(false);
        if (hintText != null) hintText.gameObject.SetActive(false);
        if (playerStatusPanel != null) playerStatusPanel.SetActive(false);
        if (currentSkillPanel != null) currentSkillPanel.SetActive(false);
        if (currentItemPanel != null) currentItemPanel.SetActive(false);
        if (formationPanel != null) formationPanel.SetActive(false);
    }
}