using UnityEngine;

public class MerchantNPC : MonoBehaviour
{
    [SerializeField]
    private DialogueData dialogue;
    [SerializeField]
    private KeyCode interactKey = KeyCode.F;
    [SerializeField]
    private GameObject interactIcon;

    private bool playerInRange = false;

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(interactKey))
        {
            UIManager.Instance.ShowShopDialog(OnTalk, OnShop, OnExit);
            UIManager.Instance.HideInteractIcon();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            UIManager.Instance.ShowInteractIcon(transform.position + Vector3.up * 2, transform);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            UIManager.Instance.HideInteractIcon();
            UIManager.Instance.HideShopDialog();
        }
    }

    public void OnTalkClick() {
        UIManager.Instance.ShowDialogue(dialogue);
        UIManager.Instance.HideShopDialog();
    }

    public void OnShopClick() {
        UIManager.Instance.ShowShop();
        UIManager.Instance.HideShopDialog();
    }

    public void OnExitClick()
    {
        UIManager.Instance.HideShopDialog();
    }

    private void OnTalk()
    {
        DialogueManager.Instance.StartDialogue(dialogue);
        UIManager.Instance.HideShopDialog();
    }

    private void OnShop()
    {
        UIManager.Instance.ShowShop();
        UIManager.Instance.HideShopDialog();
    }

    private void OnExit()
    {
        UIManager.Instance.HideShopDialog();
    }
}
