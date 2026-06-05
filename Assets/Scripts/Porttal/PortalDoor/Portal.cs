using UnityEngine;

public class Portal : MonoBehaviour
{
    public string portalID;      
    public string targetScene;   // 要去的场景
    public string targetPortalID; // 去场景后对应的门
    
    public Transform spawnPoint; // 玩家出生点（门口） 
} 
