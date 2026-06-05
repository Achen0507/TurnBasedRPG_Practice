using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance { get; private set; }

    [Header("面板")]
    public GameObject inventoryPanel;

    [Header("角色列表")]
    public Transform characterListContainer;
    public GameObject characterSlotPrefab;

    [Header("物品列表")]
    public Transform itemListContainer;
    public GameObject itemSlotPrefab;

    [Header("TopPanel")]
    public Text AttackText;
    public Text DefendText;
    public Text SpeedText;
    public Text YunText;

    [Header("页面")]
    public GameObject characterPage;
    public GameObject itemPage;
    public GameObject equipPage;
    public GameObject skillPage;
    public GameObject formationPage;
    public GameObject saveLoadPage;

    [Header("TopPanel")]
    public GameObject topPanel;
    [Header("右侧面板")]
    public GameObject rightPanel;
    [Header("中间左侧面板")]
    public GameObject center_LeftPanel;

    [Header("底部菜单")]
    public Button characterTab;
    public Button itemTab;      // 道具
    public Button equipTab;     // 装备
    public Button skillTab;     // 法术
    public Button formationTab; // 阵型
    public Button teleportTab;  // 传送
    public Button closeButton;

    public Text detailDesc;

    private List<CharacterSlotUI> characterSlots = new List<CharacterSlotUI>();
    private int currentCharacterIndex = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); }
    }

    private void Start()
    {
        inventoryPanel.SetActive(false);

        if (characterTab != null) characterTab.onClick.AddListener(() => SwitchPage(TabType.Character));
        if (itemTab != null) itemTab.onClick.AddListener(() => SwitchPage(TabType.Item));
        if (equipTab != null) equipTab.onClick.AddListener(() => SwitchPage(TabType.Equip));
        if (skillTab != null) skillTab.onClick.AddListener(() => SwitchPage(TabType.Skill));
        if (formationTab != null) formationTab.onClick.AddListener(() => SwitchPage(TabType.Formation));
        if (teleportTab != null) teleportTab.onClick.AddListener(() => SwitchPage(TabType.SaveLoad));
        if (closeButton != null) closeButton.onClick.AddListener(CloseInventory);

        var stats = PlayerStatsContainer.Instance?.stats;
        if (stats != null)
        {
            stats.OnLevelUp += RefreshAll;
        }

    }
    private void OnEnable()
    {
        RefreshAll();
    }
    public void RefreshTopPanel()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        var container = player?.GetComponent<PlayerStatsContainer>();
        var stats = container?.stats;

        if (stats == null) return;
   
        if (AttackText != null) AttackText.text = $"武：{stats.GetAttack()}";
        if (DefendText != null) DefendText.text = $"防：{stats.GetDefense()}";
        if (SpeedText != null) SpeedText.text = $"速：{stats.GetSpeed()}";
        if (YunText != null) YunText.text = $"运：{stats.GetYun()}";

        if (characterPage != null && characterPage.activeSelf)
        {
            characterPage.GetComponent<CharacterPage>()?.Refresh();
        }
    }

    private void SwitchPage(TabType page)
    {
        if (characterPage != null) characterPage.SetActive(false);
        if (itemPage != null) itemPage.SetActive(false);
        if (equipPage != null) equipPage.SetActive(false);
        if (skillPage != null) skillPage.SetActive(false);
        if (formationPage != null) formationPage.SetActive(false);
        if (saveLoadPage != null) saveLoadPage.SetActive(false);

        if (topPanel != null) topPanel.SetActive(true);
        if (rightPanel != null) rightPanel.SetActive(true);
        if (center_LeftPanel != null) center_LeftPanel.SetActive(true);

        switch (page)
        {
            case TabType.Character:
                characterPage.SetActive(true);
                if (topPanel != null) topPanel.SetActive(false);   
                if (rightPanel != null) rightPanel.SetActive(false);    
                if (center_LeftPanel != null) center_LeftPanel.SetActive(false);
                characterPage.GetComponent<CharacterPage>()?.Refresh();
                break;
            case TabType.Item:
                if (itemPage != null)
                {
                    itemPage.SetActive(true);
                    itemPage.GetComponent<ItemPage>()?.Refresh();
                }
                break;
            case TabType.Equip:
                if (equipPage != null)
                {
                    equipPage.SetActive(true);
                    equipPage.GetComponent<EquipPage>()?.Refresh(currentCharacterIndex);
                }
                break;
            case TabType.Skill:
                if (skillPage != null) skillPage.SetActive(true);
                break;
            case TabType.Formation:
                if (formationPage != null) formationPage.SetActive(true);
                break;
            case TabType.SaveLoad:
                if (saveLoadPage != null) saveLoadPage.SetActive(true);
                break;
        }
    }

    public void OpenInventory()
    {
        if (transform.parent != null && !transform.parent.gameObject.activeSelf)
            transform.parent.gameObject.SetActive(true);

        if (inventoryPanel.activeSelf)
        {
            inventoryPanel.SetActive(false);
        }

        inventoryPanel.SetActive(true);
        RefreshCharacterList();
        RefreshTopPanel();
        SwitchPage(TabType.Character);

        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            var movement = player.GetComponent<PlayerMovement>();
            if (movement != null) movement.enabled = false;
            var navMovement = player.GetComponent<PlayerNavMovement>();
            if (navMovement != null) navMovement.enabled = false;
            var agent = player.GetComponent<NavMeshAgent>();
            if (agent != null && agent.isOnNavMesh)
            {
                agent.isStopped = true;
                agent.ResetPath();
            }
            var controller = player.GetComponent<PlayerController>();
            if (controller != null) controller.enabled = false;
        }
    }

    public void CloseInventory()
    {
        inventoryPanel.SetActive(false);

        var player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            var movement = player.GetComponent<PlayerMovement>();
            if (movement != null) movement.enabled = true;
            var agent = player.GetComponent<NavMeshAgent>();
            if (agent != null && agent.isOnNavMesh)
            {
                agent.isStopped = false;
            }
            var controller = player.GetComponent<PlayerController>();
            if (controller != null) controller.enabled = true;
        }
    }

    private void RefreshCharacterList()
    {
        foreach (var slot in characterSlots) Destroy(slot.gameObject);
        characterSlots.Clear();

        // TODO: 从队伍系统获取所有角色
        var player = GameObject.FindGameObjectWithTag("Player");
        var container = player?.GetComponent<PlayerStatsContainer>();

        if (container != null)
        {
            var slotObj = Instantiate(characterSlotPrefab, characterListContainer);
            var slotUI = slotObj.GetComponent<CharacterSlotUI>();
            slotUI.Init(0, "景天", OnCharacterSelected, container.stats);
            characterSlots.Add(slotUI);
        }
    }

    private void OnCharacterSelected(int index)
    {
        currentCharacterIndex = index;
        RefreshTopPanel();

        if (equipPage != null && equipPage.activeSelf)
            equipPage.GetComponent<EquipPage>()?.Refresh(index);
    }

    public void RefreshAll()
    {
        RefreshTopPanel();
        RefreshCharacterList();

        if (characterPage != null && characterPage.activeSelf)
            characterPage.GetComponent<CharacterPage>()?.Refresh();
    }
}