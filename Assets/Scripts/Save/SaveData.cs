using System.Collections.Generic;
using UnityEngine;

[SerializeField]
public class SaveData 
{
    //存档相关
    public string locationName;   
    public float playTime;        
    public string saveTime;   

    //玩家属性
    public int level;
    public int currentHp;
    public int currentMp;
    public int currentQili;
    public int currentExp;
    public int totalExp;
    public int gold;

    public List<string> equippedItems;   
    public List<string> learnedSkills;  
    public Dictionary<string, int> skillLevels;  
    public Dictionary<string, int> skillUses;    

    //站位
    public int formationIndex;

    //场景和位置
    public string sceneName;
    public float playerX,playerY,playerZ;

    //背包
    public List<ItemSlotData> inventory;

    public List<int> killedMonsters;
    public List<string> openedChests; 

    //剧情占位
    public int stroyProgress = 1;
}

[SerializeField]
public class ItemSlotData {
    public string itemId;
    public int amount;
}
