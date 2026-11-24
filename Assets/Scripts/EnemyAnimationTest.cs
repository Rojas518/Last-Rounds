using UnityEngine;
using UnityEngine.InputSystem;

public class EnemyAnimationTest : MonoBehaviour
{
    [SerializeField] Animator animator;

    void Start()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (Keyboard.current == null || animator == null)
            return;

        bool isWalking = Keyboard.current.yKey.isPressed;

        animator.SetBool("isWalking", isWalking);

        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            animator.SetTrigger("attack");
        }
    }
}
