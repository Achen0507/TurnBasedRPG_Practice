using UnityEngine;
using System.Collections;

public class PortalManager : MonoBehaviour
{
    public static PortalManager Instance;
    private bool isTeleporting = false;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Teleport(Portal portal)
    {
        if (portal == null) return;
        isTeleporting = true;
        StartCoroutine(LoadSceneAndTeleport(portal));
    }

    IEnumerator LoadSceneAndTeleport(Portal portal)
    {
        string targetScene = portal.targetScene;
        string targetPortalID = portal.targetPortalID;

        if (LoadingScreen.Instance == null)
        {
            isTeleporting = false;
            yield break;
        }

        LoadingScreen.Instance.LoadScene(targetScene, () =>
        {
            StartCoroutine(DelayedTeleport(targetPortalID));
        });

        yield return null;
    }

    private IEnumerator DelayedTeleport(string targetPortalID)
    {
        int retry = 0;
        Portal dest = null;

        while (retry < 20)
        {
            Portal[] portals = FindObjectsOfType<Portal>();

            foreach (var p in portals)
            {
                if (p.portalID == targetPortalID)
                {
                    dest = p;
                    break;
                }
            }

            if (dest != null) break;

            retry++;
            yield return new WaitForSeconds(0.1f);
        }

        if (dest != null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                player.transform.SetPositionAndRotation(dest.spawnPoint.position, dest.spawnPoint.rotation);
            }
            else
            {
                Debug.LogError("找不到玩家！");
            }
        }
        else
        {
            Debug.LogError($"传送失败！找不到目标门: {targetPortalID}");
        }

        UIManager.Instance.EnablePlayerMovement();
        isTeleporting = false;
    }
}