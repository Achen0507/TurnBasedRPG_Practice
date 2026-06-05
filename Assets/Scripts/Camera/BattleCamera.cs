using System.Collections;
using UnityEngine;

public class BattleCamera : MonoBehaviour
{
    public static BattleCamera Instance { get; private set; }

    [Header("战斗视角")]
    public Transform battleViewPoint;      // 战斗时的相机位置（默认视角）
    public Transform victoryViewPoint;     // 胜利时的相机位置（玩家正面）

    [Header("过渡设置")]
    public float moveDuration = 0.8f;
    public AnimationCurve moveCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private Camera mainCam;
    private Vector3 startPos;
    private Quaternion startRot;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); }
    }

    private void Start()
    {
        mainCam = Camera.main;
    }

    /// <summary>
    /// 切换到战斗视角（战斗开始时调用）
    /// </summary>
    public void SwitchToBattleView() {
        if (battleViewPoint != null) {
            mainCam.transform.position =battleViewPoint.position;
            mainCam.transform.rotation = battleViewPoint.rotation;
        }
    }

    /// <summary>
    /// 切换到胜利视角（胜利时调用）
    /// </summary>
    public IEnumerator SwitchToVictoryView(Transform target) {
        if (victoryViewPoint != null) {
            startPos = mainCam.transform.position;
            startRot = mainCam.transform.rotation;

            Vector3 targetPos = victoryViewPoint.transform.position;
            Quaternion targetRot = victoryViewPoint.transform.rotation;

            float elapsed = 0f;
            while (elapsed < moveDuration) {
                elapsed += Time.deltaTime;
                float t = moveCurve.Evaluate(elapsed / moveDuration);
                mainCam.transform.position = Vector3.Lerp(startPos, targetPos,t);
                mainCam.transform.rotation = Quaternion.Lerp(startRot, targetRot,t);
                yield return null;
            }

            mainCam.transform.position = targetPos;
            mainCam.transform.rotation = targetRot;
        }
    }

    /// <summary>
    /// 设置胜利视角的目标位置（以玩家为参考）
    /// </summary>
    public void SetVictoryViewTarget(Transform player) {
        if (victoryViewPoint == null) {
            // 动态创建胜利视角点
            GameObject go = new GameObject("VictoryViewPoint");
            victoryViewPoint = go.transform;
            DontDestroyOnLoad(go);
        }
        // 玩家正面 3 米，高度 1.5 米
        victoryViewPoint.position = player.position + player.forward * 3f + Vector3.up * 1.5f;
        victoryViewPoint.LookAt(player.position + Vector3.up * 1f);
    }
}
