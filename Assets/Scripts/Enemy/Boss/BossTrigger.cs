using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BossTrigger : MonoBehaviour
{
    [Header("Boss 数据")]
    public EnemyData bossData;
    public int bossId;

    [Header("对话")]
    public DialogueData beforeBattleDialogue;   // 战前对话
    public DialogueData afterBattleDialogue;    // 战后对话

    private bool playerInRange = false;
    private bool isDefeated = false;

    private void Start()
    {
        if (GameManager.Instance.IsBossDefeated(bossId)) {
            isDefeated = true;
            gameObject.SetActive(false);
            return;
        }

        if (GameManager.Instance.IsMonsterDead(bossId))
        {
            isDefeated = true;
            gameObject.SetActive(false);
            return;
        }
    }
    private void Update()
    {
        if (playerInRange && !isDefeated && Input.GetKeyDown(KeyCode.F)) {
            if (beforeBattleDialogue != null)
            {
                UIManager.Instance.HideInteractIcon();
                UIManager.Instance.ShowDialogue(beforeBattleDialogue);
                DialogueManager.Instance.OnDialogueEnd += StartBossBattle;
            }
            else
            {
                StartBossBattle();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isDefeated) return;
        if (!other.CompareTag("Player")) return;

        playerInRange = true;
        UIManager.Instance.ShowInteractIcon(transform.position + Vector3.up);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = false;
        UIManager.Instance.HideInteractIcon();
    }

    private void StartBossBattle() {
        DialogueManager.Instance.OnDialogueEnd -= StartBossBattle;

        playerInRange = false;

        // 设置战斗数据
        BattleData.isBoss = true;
        BattleData.isBossBattle = true;
        BattleData.enemyList = new List<EnemyData> { bossData };
        BattleData.triggerMonsterId = bossId;

        BattleData.bossSceneName = gameObject.scene.name;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            BattleData.playerPosition = player.transform.position;
            BattleData.hasSavedPosition = true;
        }

        SceneManager.LoadScene("Battle01Scene");
    }

    public void OnBossDefeated() {
        isDefeated = true;
        GameManager.Instance.MarkBossDefeated(bossId);

        if (afterBattleDialogue != null)
        {
            UIManager.Instance.ShowDialogue(afterBattleDialogue);
        }

        gameObject.SetActive(false);
    }
}
