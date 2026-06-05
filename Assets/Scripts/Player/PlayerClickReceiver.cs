using UnityEngine;

public class PlayerClickReceiver : MonoBehaviour
{
    void OnMouseDown()
    {
        PlayerBattleUnit playerUnit = GetComponent<PlayerBattleUnit>();
        if (playerUnit == null)
        {
            playerUnit = FindObjectOfType<PlayerBattleUnit>();
        }

        if (playerUnit != null)
        {
            BattleManager.Instance.OnTargetSelected(playerUnit);
        }
    }
}