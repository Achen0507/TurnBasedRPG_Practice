using UnityEngine;

public class NPCTrigger : MonoBehaviour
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
        if (playerInRange && Input.GetKeyDown(interactKey)) {
            DialogueManager.Instance.StartDialogue(dialogue);

            if (interactIcon != null)
                interactIcon.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (!DialogueManager.Instance.IsDialogueActive())
            {
                UIManager.Instance.ShowInteractIcon(transform.position);
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")){
            playerInRange = false;
            UIManager.Instance.HideInteractIcon();
        }

        DialogueManager.Instance.ForceEndDialogue();
    }

    public void ShowIconIfPlayerInRange() {
        if (playerInRange && !DialogueManager.Instance.IsDialogueActive())
        {
            UIManager.Instance.ShowInteractIcon(transform.position);
        }
    }
}
