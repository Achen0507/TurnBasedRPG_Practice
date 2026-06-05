using UnityEngine;

public class TriggerPortal : MonoBehaviour
{
    private Portal portal;

    private void Awake()
    {
        portal = GetComponent<Portal>();
    }

    private void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player")) {
            if (!other.CompareTag("Player")) return;
            PortalManager.Instance.Teleport(portal);
        }
    }
}