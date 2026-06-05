using UnityEngine;

public class PlayerStatsContainer : MonoBehaviour
{
    public static PlayerStatsContainer Instance { get; private set; }

    [Header("角色数据")]
    public CharacterData characterData; 

    [Header("初始等级")]
    public int startLevel = 1;

    public CharacterStats stats { get; private set; }
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            stats = new CharacterStats(characterData, startLevel);
            stats.Init(startLevel);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        
    }
}
