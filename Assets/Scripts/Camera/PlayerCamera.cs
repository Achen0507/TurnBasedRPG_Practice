using System.Collections;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [Header("目标")]
    public Transform target;

    [Header("滚轮设置")]
    public float scrollMultiplier = 20f;

    [Header("镜头距离")]
    public float distance = 5f;

    [Header("角度设置")]
    public float pitchAngle = 35f;
    public float rotationSpeed = 100f;

    [Header("平滑")]
    public float smoothTime = 0.02f;

    private float currentYaw = 0f; 
    private Vector3 currentVelocity;  

    private void Start()
    {
        if (target == null) target = GameObject.FindWithTag("Player")?.transform;


        Vector3 playerForward = target.forward;
        float playerAngle = Mathf.Atan2(playerForward.x, playerForward.z) * Mathf.Rad2Deg;
        currentYaw = playerAngle + 180f;

        StartCoroutine(DelayedCameraInit());
    }
    private IEnumerator DelayedCameraInit()
    {
        yield return null;
        UpdateCamPos(true);
        transform.LookAt(target);
    }
    private void LateUpdate()
    {
        if (target == null || target.gameObject == null) {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if(player != null)
            { 
                target = player.transform;
            }
            if (target == null) return;
        }
 
        HandleRotation();
        UpdateCamPos();
    }

    /// <summary>
    /// 鼠标滚轮旋转相机
    /// 向上滚动 → 向左旋转
    /// 向下滚动 → 向右旋转
    /// </summary>
    private void HandleRotation()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll != 0)
        {
            // 向上滚动为负，向下滚动为正
            // 向上滚动时向左旋转（-）
            // 向下滚动时向右旋转（+）
            float delta = scroll * rotationSpeed * Time.deltaTime * scrollMultiplier;
            currentYaw += delta;
        }
    }

    /// <summary>
    /// 更新相机位置（围绕 target 旋转）
    /// </summary>
    private void UpdateCamPos(bool instant = false)
    {
        float radYaw = currentYaw * Mathf.Deg2Rad;  
        float radPitch = pitchAngle * Mathf.Deg2Rad;  

        // 计算相机相对玩家的偏移方向
        Vector3 direction = new Vector3(
            Mathf.Sin(radYaw) * Mathf.Cos(radPitch),
            Mathf.Sin(radPitch),
            Mathf.Cos(radYaw) * Mathf.Cos(radPitch)
            );
        Vector3 desiredPos = target.position + direction * distance;


        transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref currentVelocity, smoothTime);
        transform.LookAt(target);
    }

    /// <summary>
    /// 获取相机的正前方方向（用于角色移动）
    /// </summary>
    public Vector3 GetCamForward()
    {
        Vector3 forward = transform.forward;
        forward.y = 0;
        return forward.normalized;
    }

    /// <summary>
    /// 获取相机的正右方向（用于角色移动）
    /// </summary>
    public Vector3 GetCamRight()
    {
        Vector3 right = transform.right;
        right.y = 0;
        return right.normalized;
    }
}