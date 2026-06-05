using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class SavePage : MonoBehaviour
{
    public Transform slotContainer;
    public GameObject slotPrefab;
    public int maxSaveSlots = 10;
    public bool isSaveMode = true;
    public GameObject[] panelsToHide;
    private int selectedSlot = -1;

    private void Start()
    {
        Button[] buttons = GetComponentsInChildren<Button>(true);

        foreach (Button btn in buttons)
        {
            if (btn.name == "Load")
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => {
                    OnLoadButtonClick();
                });
            }
            else if (btn.name == "Save")
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(OnSaveButtonClick);
            }
        }
    }
    private void OnEnable()
    {
        HidePanels();
        Refresh();
    }
    private void OnDisable()
    {
        ShowPanels();
    }

    public void Refresh()
    {
        foreach (Transform child in slotContainer)
        {
            Destroy(child.gameObject);
        }

        for (int i = 1; i <= maxSaveSlots; i++)
        {
            int slotIndex = i;
            GameObject slotObj = Instantiate(slotPrefab, slotContainer);
            SaveSlotUI slotUI = slotObj.GetComponent<SaveSlotUI>();

            bool hasSave = SaveSystem.HasSave(slotIndex);

            if (hasSave)
            {
                SaveData data = SaveSystem.Load(slotIndex);
                slotUI.SetData(slotIndex, data);
            }
            else {
                slotUI.SetEmpty(slotIndex);
            }

            slotUI.GetComponent<Button>().onClick.AddListener(() => OnSlotClick(slotIndex));
        }
    }

    private void OnSlotClick(int slotIndex) {
        if (selectedSlot != -1)
        {
            Transform prevSlot = slotContainer.GetChild(selectedSlot - 1);
            prevSlot.GetComponent<SaveSlotUI>().SetHighlight(false);
        }
        selectedSlot = slotIndex;

        Transform currentSlot = slotContainer.GetChild(slotIndex - 1);
        currentSlot.GetComponent<SaveSlotUI>().SetHighlight(true);
    }
    public void OnSaveButtonClick()
    {
        if (selectedSlot == -1)
        {
            return;
        }
        GameManager.Instance.SavaGame(selectedSlot);
        Refresh();
    }

    public void OnLoadButtonClick()
    {
        if (selectedSlot == -1)
        {
            return;
        }

        ClosePanel();

        GameManager.Instance.LoadGame(selectedSlot);
    }

    public void SetSaveMode() {
        isSaveMode = true;
        Refresh();
    }

    public void SetLoadMode()
    {
        isSaveMode = false;
        Refresh();
    }

    public void OpenPanel()
    { 
        Transform current = transform.parent;
        while (current != null)
        {
            current.gameObject.SetActive(true);
            current = current.parent;
        }

        DisablePlayerMovement();

        gameObject.SetActive(true);
        transform.SetAsLastSibling();  

        HidePanels();
        Refresh();
    }

    public void ClosePanel()
    {
        gameObject.SetActive(false);
        ShowPanels(); 

        EnablePlayerMovement();
    }

    private void HidePanels()
    {
        foreach (GameObject panel in panelsToHide)
        {
            if (panel != null) panel.SetActive(false);
        }
    }

    private void ShowPanels()
    {
        foreach (GameObject panel in panelsToHide)
        {
            if (panel != null) panel.SetActive(true);
        }
    }

    private void DisablePlayerMovement()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerMovement movement = player.GetComponent<PlayerMovement>();
            if (movement != null) movement.enabled = false;

            PlayerController controller = player.GetComponent<PlayerController>();
            if (controller != null) controller.enabled = false;

            NavMeshAgent agent = player.GetComponent<NavMeshAgent>();
            if (agent != null && agent.isOnNavMesh && agent.isActiveAndEnabled)
            {
                agent.isStopped = true;
                agent.ResetPath();
            }
        }
    }

    private void EnablePlayerMovement()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            PlayerMovement movement = player.GetComponent<PlayerMovement>();
            if (movement != null) movement.enabled = true;

            PlayerController controller = player.GetComponent<PlayerController>();
            if (controller != null) controller.enabled = true;

            NavMeshAgent agent = player.GetComponent<NavMeshAgent>();
            if (agent != null)
            {
                agent.isStopped = false;
                agent.ResetPath(); 
                agent.enabled = true; 
            }
        }
    }
}
