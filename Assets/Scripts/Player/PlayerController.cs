using UnityEngine;
using UnityEngine.AI;

public class PlayerController : MonoBehaviour
{
     [Header("组件引用")]
    private PlayerMovement playerMovement;
    private PlayerNavMovement playerNavMovement;

    public static PlayerController Instance;

    void Awake()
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

    private void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        playerNavMovement = GetComponent<PlayerNavMovement>();

        playerMovement.enabled = true;
        playerNavMovement.enabled = false;
    }
    private void Update()
    {
        HandleMouseClickInput();  // 鼠标点击模式
        HandleWASDInput();        // WASD 模式
    }

    /// <summary>
    /// 处理 WASD 输入（默认移动方式）
    /// </summary>
    private void HandleWASDInput()
    {
        // 对话进行中，禁止移动
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive()) return;
        if (playerMovement == null) return;

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 moveDirection = GetMoveDirection(horizontal, vertical);
        playerMovement.Move(moveDirection);

        if (moveDirection.magnitude > 0.01f)
        {
            playerMovement.enabled = true;
            playerNavMovement.enabled = false;
            NavMeshAgent agent = playerNavMovement.GetComponent<NavMeshAgent>();
            if(agent!=null)agent.enabled = false;

            playerNavMovement.StopMoving();
        }
    }
    /// <summary>
    /// 处理鼠标点击输入
    /// </summary>
    private void HandleMouseClickInput()
    {
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive()) return;
        if (playerNavMovement == null) { return; }

        Camera cam = Camera.main;
        if (cam == null)
        {
            cam = FindObjectOfType<Camera>();
            if (cam == null) return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 50))
            {
                if (hit.collider.CompareTag("Ground") || hit.collider.name == "Ground")
                {
                    playerMovement.enabled = false;
                    playerNavMovement.enabled = true;
                    NavMeshAgent agent = playerNavMovement.GetComponent<NavMeshAgent>();
                    if (agent != null) agent.enabled = true;

                    playerNavMovement.MoveToPosition(hit.point);
                }
            }
        }
    }

    private Vector3 GetMoveDirection(float horizontal, float vertical)
    {
        Camera cam = Camera.main;
        if (cam != null )
        {
            Vector3 forward = GetCameraForward();
            forward.y = 0;
            Vector3 right = GetCameraRight();
            right.y = 0;
            return (forward * vertical + right * horizontal).normalized;
        }
        else
        {
            return new Vector3(horizontal, 0, vertical).normalized;
        }
    }

    /// <summary>
    /// 获取相机的水平前方向
    /// </summary>
    private Vector3 GetCameraForward()
    {
        Camera cam = Camera.main;
        if (cam == null) return Vector3.forward;

        Vector3 forward = cam.transform.forward;
        forward.y = 0; 
        return forward.normalized;
    }

    /// <summary>
    /// 获取相机的水平右方向
    /// </summary>
    private Vector3 GetCameraRight()
    {
        Camera cam = Camera.main;
        if (cam == null) return Vector3.right;

        Vector3 right = cam.transform.right;
        right.y = 0;
        return right.normalized;
    }

    /// <summary>
    /// 切换到 WASD 移动模式
    /// </summary>
    public void SwithToWASDMove()
    {
        playerMovement.enabled = true;
        playerNavMovement.enabled = false;
        playerNavMovement.StopMoving();
    }
    /// <summary>
    /// 切换到鼠标点击移动模式
    /// </summary>
    public void SwitchToMouseClickMove()
    {
        playerMovement.enabled =false;
        playerNavMovement.enabled =true;
        playerNavMovement.ForceUpdatePosition();

    }
}
