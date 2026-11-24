
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("Enemy Settings")]
    [SerializeField] Animator animator;
    [SerializeField] float walkSpeed = 1.5f;
    [SerializeField] float walkDistance = 5f;

    private bool isWalking = false;
    private Vector3 targetPosition;

    void Start()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        animator.SetBool("IsWalking", false);
    }

    void Update()
    {
        if (isWalking)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                walkSpeed * Time.deltaTime
            );

            if (Vector3.Distance(transform.position,
                targetPosition) < 0.01f)
            {
                StopWalking();
            }
        }
    }

    public void StartWalking()
    {
        targetPosition = transform.position +
                         transform.forward * walkDistance;

        isWalking = true;
        animator.SetBool("IsWalking", true);
    }

    public void StopWalking()
    {
        isWalking = false;
        animator.SetBool("IsWalking", false);
    }
}
