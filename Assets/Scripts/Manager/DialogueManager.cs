using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public GameObject dialoguePanelPrefab; 

    [Header("UI 组件")]
    public GameObject dialoguePanel;
    public Text npcNameText;
    public Text dialogueText;
    public Transform optionsPanel;              
    public GameObject optionButtonPrefab;     
    public Button nextButton;

    [Header("设置")]
    public float defaultTypingSpeed = 0.05f;

    private DialogueData currentDialogue;
    private int currentNodeIndex = 0;
    private bool isTyping = false;
    private Coroutine typingCoroutine;
    private List<GameObject> currentOptions = new List<GameObject>();

    [Header("立绘")] 
    public Image npcPortrait;      // NPC 立绘 Image 组件
    public Image playerPortrait;   // 玩家立绘 Image 组件
    public string playerName = "Player";  

    public event System.Action OnDialogueEnd;

    public static DialogueManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else {
            Destroy(gameObject);
        }

       
        if (nextButton != null) { nextButton.onClick.AddListener(OnNextButtonClick); }
    }
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    private void OnSceneLoaded(Scene scenen, LoadSceneMode mode) {
        BindUIComponents();
    }
    private void BindUIComponents()
    {
        if (UIManager.Instance == null) return;

        dialoguePanel = UIManager.Instance.currentDialoguePanel;

        if (dialoguePanel != null)
        {
            npcNameText = dialoguePanel.transform.Find("NPCNameText")?.GetComponent<Text>();
            dialogueText = dialoguePanel.transform.Find("DialogueText")?.GetComponent<Text>();
            optionsPanel = dialoguePanel.transform.Find("OptionPanel");
            nextButton = dialoguePanel.transform.Find("NextButton")?.GetComponent<Button>();
            playerPortrait = dialoguePanel.transform.Find("PlayerPortrait")?.GetComponent<Image>();
            npcPortrait = dialoguePanel.transform.Find("NPCPortrait")?.GetComponent<Image>();
        }
        else
        {
            Debug.LogWarning("DialoguePanel 不存在，请确保 UIManager 已生成");
        }

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);
    }
    void Update()
    {
        if (dialoguePanel != null && dialoguePanel.activeSelf && Input.GetKeyDown(KeyCode.Space))
        {
            OnNextButtonClick();
        }
    }
    public bool IsDialogueActive() {
        if (dialoguePanel == null) return false;
        return dialoguePanel.activeSelf;
    }

    public void StartDialogue(DialogueData dialogue) {
        if (dialoguePanel == null)
        {
            BindUIComponents(); 
        }

        if (dialoguePanel == null)
        {
            Debug.LogError("DialoguePanel 未找到！请确保场景中有正确的 DialoguePanel");
            return;
        }

        currentDialogue = dialogue;
        currentNodeIndex = 0;

        if (!dialoguePanel.activeSelf)
        {
            dialoguePanel.SetActive(true);
        }

        npcNameText.text = dialogue.npcName;
        ShowCurrentNode();
    }

    void ShowCurrentNode() {
        if (currentDialogue == null || currentDialogue.nodes == null || currentDialogue.nodes.Length == 0)
        {
            EndDialogue();
            return;
        }

        if (currentNodeIndex >= currentDialogue.nodes.Length)
        {
            EndDialogue();
            return;
        }

        if (currentNodeIndex >= currentDialogue.nodes.Length) {
            EndDialogue();
            return;
        }

        DialogueNode node = currentDialogue.nodes[currentNodeIndex];

        npcNameText.text = string.IsNullOrEmpty(node.speaker) ? currentDialogue.npcName : node.speaker;

        // 根据说话者切换立绘
        if (node.speaker == playerName)
        {
            // 玩家说话：显示玩家立绘，隐藏 NPC 立绘
            if (playerPortrait != null) playerPortrait.gameObject.SetActive(true);
            if (npcPortrait != null) npcPortrait.gameObject.SetActive(false);
        }
        else {
            // NPC 说话：显示 NPC 立绘，隐藏玩家立绘
            if (npcPortrait != null && npcPortrait.sprite != null) { npcPortrait.gameObject.SetActive(true); }
            else if (npcPortrait != null) { npcPortrait.gameObject.SetActive(false); }

            // 隐藏玩家立绘
            if (playerPortrait != null)
            {
                playerPortrait.gameObject.SetActive(false);
            }
        }

        if (typingCoroutine != null) StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeNode(node));

        ClearOptions();

        if (node.options == null || node.options.Length == 0) {
            if (nextButton != null) nextButton.gameObject.SetActive(true);
        }
        else {
            if (nextButton != null)
                nextButton.gameObject.SetActive(false);
        }
    }
    IEnumerator TypeNode(DialogueNode node)
    {
        isTyping = true;
        dialogueText.text = "";
        float speed = node.typingSpeed > 0 ? node.typingSpeed : defaultTypingSpeed;

        foreach (char letter in node.content.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(speed);
        }

        isTyping = false;
        typingCoroutine = null;

        if (node.options != null && node.options.Length > 0)
        {
            ShowOptions(node.options);
        }
    }

    void ShowOptions(DialogueOption[] options)
    {
        foreach (DialogueOption option in options)
        {
            GameObject btnObj = Instantiate(optionButtonPrefab, optionsPanel);
            Button btn = btnObj.GetComponent<Button>();
            Text btnText = btnObj.GetComponentInChildren<Text>();

            if (btnText != null)
                btnText.text = option.optionText;

            int targetNodeIndex = option.nextNodeIndex;
            btn.onClick.AddListener(() => OnOptionSelected(targetNodeIndex));

            currentOptions.Add(btnObj);
        }
    }

    void OnOptionSelected(int nextNodeIndex)
    {
        currentNodeIndex = nextNodeIndex;
        ShowCurrentNode();
    }

    void OnNextButtonClick()
    {
        if (currentDialogue == null)
        {
            EndDialogue();
            return;
        }

        if (isTyping)
        {
            SkipTyping();
        }
        else
        {
            currentNodeIndex++;
            ShowCurrentNode();
        }
    }

    void SkipTyping() {
        if (typingCoroutine != null) {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        DialogueNode node = currentDialogue.nodes[currentNodeIndex];
        dialogueText.text = node.content;
        isTyping = false;

        if (node.options != null && node.options.Length > 0)
        {
            ShowOptions(node.options);
        }
    }

    void ClearOptions()
    {
        foreach (GameObject opt in currentOptions)
        {
            Destroy(opt);
        }
        currentOptions.Clear();
    }

    void EndDialogue() {
        dialoguePanel.SetActive(false);
        ClearOptions();

        if (nextButton != null)
        {
            nextButton.gameObject.SetActive(false);
        }

        OnDialogueEnd?.Invoke();

        NPCTrigger npc = FindFirstObjectByType<NPCTrigger>();
        if (npc != null) npc.ShowIconIfPlayerInRange();

        UIManager.Instance.EnablePlayerMovement();

        if (currentDialogue != null &&
            currentDialogue.nodes != null &&
            currentDialogue.nodes.Length > 0 &&
            currentDialogue.nodes[0].nextDialogue != null)
        {
            StartDialogue(currentDialogue.nodes[0].nextDialogue);
        }
    }

    public void ForceEndDialogue() {
        if (dialoguePanel != null) { dialoguePanel.SetActive(false); }
        StopAllCoroutines();
        isTyping = false;
        OnDialogueEnd?.Invoke();

        NPCTrigger npc = FindFirstObjectByType<NPCTrigger>();
        if (npc != null) npc.ShowIconIfPlayerInRange();
    }
}
