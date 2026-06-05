using UnityEngine;

public class SavePoint : MonoBehaviour
{

    private bool playerInRange = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }

    private void OnMouseDown()
    {
        if (playerInRange)
        {
            GameObject inventoryUI = UIManager.Instance.inventoryUIInstance;
            if (inventoryUI != null)
            {
                SavePage savePageScript = inventoryUI.GetComponentInChildren<SavePage>(true);
                if (savePageScript != null)
                {
                    savePageScript.SetSaveMode();
                    savePageScript.OpenPanel();
                }
                else
                {
                    Debug.LogError("找不到 SavePage 组件");
                }
            }
        }
    }
}