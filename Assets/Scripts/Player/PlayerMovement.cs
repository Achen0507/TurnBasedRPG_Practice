using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("移动相关")]
    public float moveSpeed = 2f;
    public float rotationSpeed = 10f;
    public bool isTeleporting = false;

    [Header("组件引用")]
    private CharacterController characterController;
    private Animator anim;

    private Vector3 currentMoveDir; 


    private void Start()
    {
        characterController = GetComponent<CharacterController>();
        if (characterController == null)
        {
            characterController = gameObject.AddComponent<CharacterController>();
        }

        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        if (isTeleporting) return;


        ApplyMovement();
        ApplyRotation();
    }

    public void Move(Vector3 direction)
    {
        currentMoveDir = direction;
    }

    public void SetActive(bool enabled)
    {
        if (!enabled)
        {
            currentMoveDir = Vector3.zero;
            if (anim != null)
                anim.SetBool("IsWalking", false);
        }
    }

    /// <summary>
    /// 执行移动逻辑
    /// </summary>
    private void ApplyMovement()
    {
        if (currentMoveDir.magnitude < 0.01f) return;

        Vector3 horizontalMove = currentMoveDir * moveSpeed * Time.deltaTime;

        float verticalMove = 0f;

        if (characterController.isGrounded)
        {
            RaycastHit hit;
            if (Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, out hit, 2f))
            {
                float targetY = hit.point.y;
                float currentY = transform.position.y;
                float yOffset = targetY - currentY;

                if (yOffset < 0) { verticalMove = yOffset; }
            }
            verticalMove -= 0.01f;
        }
        else
        {
            verticalMove -= 5f * Time.deltaTime;
        }

        Vector3 move = new Vector3(horizontalMove.x, verticalMove, horizontalMove.z);
        characterController.Move(move);

        if (anim != null)
        {
            anim.SetBool("IsWalking", true);
        }
    }

    /// <summary>
    /// 执行转向逻辑
    /// </summary>
    private void ApplyRotation()
    {
        if (currentMoveDir.magnitude < 0.01f)
        {
            if (anim != null)
            {
                anim.SetBool("IsWalking", false);
                return;
            }
        }

        Quaternion targetRotation = Quaternion.LookRotation(currentMoveDir);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
    }

    public void SetWalkingAnimation(bool isWalking)
    {
        if (anim != null)
        {
            anim.SetBool("IsWalking", isWalking);
        }
    }
}