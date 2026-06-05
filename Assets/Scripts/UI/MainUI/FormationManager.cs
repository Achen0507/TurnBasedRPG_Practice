using System.Collections.Generic;
using UnityEngine;

public class FormationManager : MonoBehaviour
{
    public static FormationManager Instance;

    public GameObject[] panelsToHide;

    public Transform teamContainer;
    public Transform[] slotContainers;
    public DraggableIcon playerIcon;

    private Dictionary<int, int> characterPositionMap = new Dictionary<int, int>(); 
    private Dictionary<int,GameObject> characterIconMap = new Dictionary<int, GameObject>();


    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        RegisterCharacter(1, playerIcon.gameObject);
        LoadFormation();
    }
    void OnEnable()
    {
        HidePanels();
        Refresh();
    }

    void OnDisable()
    {
        ShowPanels();
    }
    void HidePanels()
    {
        foreach (var panel in panelsToHide)
        {
            if (panel != null) panel.SetActive(false);
        }
    }

    void ShowPanels()
    {
        foreach (var panel in panelsToHide)
        {
            if (panel != null) panel.SetActive(true);
        }
    }
    public void SetCharacterPosition(int characterId, int slotIndex) {
        if (!characterPositionMap.ContainsKey(characterId))
        {
            characterPositionMap[characterId] = slotIndex;
        }
        else
        {
            characterPositionMap[characterId] = slotIndex;
        }

        GameObject icon = characterIconMap[characterId];
        if (icon != null) {
            if (slotIndex == -1)
            {
                icon.transform.SetParent(teamContainer);
                icon.transform.SetAsLastSibling();
            }
            else {
                icon.transform.SetParent(slotContainers[slotIndex]);
            }
            icon.GetComponent<RectTransform>().anchoredPosition = Vector3.zero;
        }
        SaveFormation();
    }

    public void RegisterCharacter(int characterId, GameObject icon) {
        characterIconMap[characterId] = icon;

        if (characterPositionMap.ContainsKey(characterId))
        {
            int savedSlot = characterPositionMap[characterId];
            if (savedSlot == -1)
                icon.transform.SetParent(teamContainer);
            else
                icon.transform.SetParent(slotContainers[savedSlot]);
            icon.GetComponent<RectTransform>().anchoredPosition = Vector3.zero;
        }
    }

    void SaveFormation() {
        foreach (var kvp in characterPositionMap)
        {
            PlayerPrefs.SetInt($"Formation_{kvp.Key}", kvp.Value);
        }
        PlayerPrefs.Save();
    }

    void LoadFormation()
    {
        characterPositionMap.Clear();

        int[] characterIds = { 1, 2, 3, 4 };   
        foreach (int id in characterIds)
        {
            int savedSlot = PlayerPrefs.GetInt($"Formation_{id}", -1);
            characterPositionMap[id] = savedSlot;
        }
    }

    public void Refresh()
    {
        var stats = PlayerStatsContainer.Instance?.stats;
        if (stats == null) return;

        int currentIndex = stats.currentFormationIndex;

        if (characterIconMap.ContainsKey(1))
        {
            GameObject icon = characterIconMap[1];
            SetCharacterPosition(1, currentIndex);
        }
    }
}
