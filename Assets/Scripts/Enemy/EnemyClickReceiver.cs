using UnityEngine;

public class EnemyClickReceiver : MonoBehaviour
{
    private EnemyBattleUnit enemyUnit;

    private void Start()
    {
        enemyUnit = GetComponent<EnemyBattleUnit>();
    }
    void OnMouseDown()
    {
        // 只有在战斗中才响应点击
        if (BattleManager.Instance != null && BattleManager.Instance.isInBattle)
        {
            BattleManager.Instance.OnEnemyClicked(enemyUnit);
        }
    }
}
