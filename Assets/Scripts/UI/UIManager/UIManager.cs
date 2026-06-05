using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("预制体")]
    public GameObject dialoguePanelPrefab;
    public GameObject shopUIPrefab;
    public GameObject shopDialogPrefab;
    public GameObject interactIconPrefab;

    public GameObject currentDialoguePanel;
    private GameObject currentShopUI;
    private GameObject currentShopDialog;
    private GameObject currentInteractIcon;

    public GameObject inventoryUIPrefab;
    public GameObject inventoryUIInstance;
    public GameObject playerStatusBarPrefab;
    private GameObject playerStatusBarInstance;

    public GameObject loadingScreenPrefab;
    private GameObject loadingScreenInstance;
    public GameObject InventoryUIInstance => inventoryUIInstance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            CreateUI(ref inventoryUIInstance, inventoryUIPrefab);
            CreateUI(ref playerStatusBarInstance, playerStatusBarPrefab);
            CreateUI(ref currentDialoguePanel, dialoguePanelPrefab, false);  
            CreateUI(ref currentShopUI, shopUIPrefab, false);
            CreateUI(ref currentShopDialog, shopDialogPrefab, false);
            CreateUI(ref currentInteractIcon, interactIconPrefab, false);
            CreateUI(ref loadingScreenInstance, loadingScreenPrefab, false);
        }
        else
        {
            Destroy(gameObject);
        }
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
        string sceneName = scene.name;

        if (sceneName == "Battle01Scene")
        {
            inventoryUIInstance?.SetActive(false);
            playerStatusBarInstance?.SetActive(false);
            return;  
        }

        bool isMaze = IsMazeScene(sceneName);

        if (isMaze && BattleData.currentSceneType == "Maze" && BattleData.lastMazeScene != sceneName)
        {
            GameManager.Instance.ResetMazeMonsters(BattleData.lastMazeScene);
        }

        BattleData.currentSceneType = isMaze ? "Maze" : "Town";
        if (isMaze) { BattleData.lastMazeScene = sceneName; }

        inventoryUIInstance?.SetActive(true);
        playerStatusBarInstance?.SetActive(true);

        var inventory = inventoryUIInstance?.GetComponent<InventoryUI>();
        if (inventory != null)
        {
            if (inventory.inventoryPanel.activeSelf)
                inventory.inventoryPanel.SetActive(false);
            inventory.RefreshAll();
        }

        if (BattleData.isBossBattle)
        {
            BossTrigger bossTrigger = FindObjectOfType<BossTrigger>();
            if (bossTrigger != null)
            {
                bossTrigger.OnBossDefeated();
            }
            BattleData.isBossBattle = false;
        }
    }

    private bool IsMazeScene(string sceneName) {
        string[] mazeScenes = { "Migong01Scene" }; 
        return System.Array.Exists(mazeScenes, s => s == sceneName);
    }
    private void CreateUI(ref GameObject instance, GameObject prefab, bool autoShow = true)
    {
        if (prefab != null && instance == null)
        {
            instance = Instantiate(prefab);
            DontDestroyOnLoad(instance);

            Canvas mainCanvas = FindObjectOfType<Canvas>();
            if (mainCanvas != null)
                instance.transform.SetParent(mainCanvas.transform, false);

            instance.SetActive(autoShow);
        }
    }

    public void ShowInventory()
    {
        if (inventoryUIInstance != null)
        {
            if (!inventoryUIInstance.activeSelf)
                inventoryUIInstance.SetActive(true);
            inventoryUIInstance.GetComponent<InventoryUI>().OpenInventory();
        }
    }

    public void ShowDialogue(DialogueData dialogue)
    {
        if (currentDialoguePanel != null)
        {
            HideInteractIcon();
            DisablePlayerMovement();

            currentDialoguePanel.SetActive(true);
            DialogueManager.Instance.StartDialogue(dialogue);
        }
        else
        {
            Debug.LogError("currentDialoguePanel 为空，请检查预制体");
        }
    }

    public void ShowShop()
    {
        if (currentShopUI != null)
        {
            DisablePlayerMovement();
            currentShopUI.SetActive(true);
            ShopUI shopUI = currentShopUI.GetComponent<ShopUI>();
            if (shopUI != null)
                shopUI.OpenShop();
        }
        else
        {
            Debug.LogError("currentShopUI 为空，请检查预制体");
        }
    }

    public void ShowShopDialog(System.Action onTalk, System.Action onShop, System.Action onExit)
    {
        if (currentShopDialog != null)
        {
            DisablePlayerMovement();

            var dialogUI = currentShopDialog.GetComponent<ShopDialogUI>();
            if (dialogUI != null)
            {
                dialogUI.SetCallbacks(onTalk, onShop, onExit);
            }
            currentShopDialog.SetActive(true);
        }
        else
        {
            Debug.LogError("currentShopDialog 为空，请检查预制体");
        }
    }

    public void HideShopDialog()
    {
        if (currentShopDialog != null)
            currentShopDialog.SetActive(false);
            EnablePlayerMovement(); 
    }

    public void ShowInteractIcon(Vector3 position, Transform parent = null)
    {
        if (currentInteractIcon != null)
        {
            RectTransform rect = currentInteractIcon.GetComponent<RectTransform>();
            if (rect != null)
            {
                Camera sceneCamera = Camera.main;
                if (sceneCamera == null)
                {
                    sceneCamera = FindObjectOfType<Camera>();
                }
                if (sceneCamera != null)
                {
                    Vector2 screenPos = sceneCamera.WorldToScreenPoint(position);
                    rect.position = screenPos;
                }
            }
            currentInteractIcon.SetActive(true);
        }
    }

    public void HideInteractIcon()
    {
        if (currentInteractIcon != null)
            currentInteractIcon.SetActive(false);
    }

    private void DisablePlayerMovement()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerMovement movement = player.GetComponent<PlayerMovement>();
            if (movement != null) movement.enabled = false;

            NavMeshAgent agent = player.GetComponent<NavMeshAgent>();
            if (agent != null && agent.isOnNavMesh && agent.isActiveAndEnabled)
            {
                agent.isStopped = true;
            }

            PlayerController controller = player.GetComponent<PlayerController>();
            if (controller != null) controller.enabled = false;
        }
    }

    public void EnablePlayerMovement()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerMovement movement = player.GetComponent<PlayerMovement>();
            if (movement != null) movement.enabled = true;

            NavMeshAgent agent = player.GetComponent<NavMeshAgent>();
            if (agent != null && agent.isOnNavMesh)
            {
                agent.isStopped = false;
            }

            PlayerController controller = player.GetComponent<PlayerController>();
            if (controller != null) controller.enabled = true;
        }
    }
}