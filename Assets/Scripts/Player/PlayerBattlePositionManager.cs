using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class PlayerBattlePositionManager : MonoBehaviour
{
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
        if (scene.name != "Battle01Scene" && BattleData.hasSavedPosition)
        {
            NavMeshAgent agent = GetComponent<NavMeshAgent>();
            if (agent != null && agent.enabled)
            {
                agent.enabled = false;
                transform.position = BattleData.playerPosition;
                agent.Warp(BattleData.playerPosition);
                agent.enabled = true;
            }
            else
            {
                transform.position = BattleData.playerPosition;
            }

            BattleData.hasSavedPosition = false;
        }
    }
}