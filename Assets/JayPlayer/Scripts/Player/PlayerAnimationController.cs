
using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    private Animator animator;
    private CharacterController controller;
    private PlayerController player;

    void Start()
    {
        // Get Animator from Remy
        animator = GetComponent<Animator>();

        // Get Player components from parent
        controller = GetComponentInParent<CharacterController>();
        player = GetComponentInParent<PlayerController>();
    }

    void Update()
    {
        if (animator == null ||
            controller == null ||
            player == null)
            return;

        // Get actual movement velocity
        Vector3 velocity = controller.velocity;

        // Ignore vertical movement
        velocity.y = 0f;

        // Check if player is moving
        bool isMoving =
            controller.isGrounded &&
            velocity.sqrMagnitude > 0.01f;

        // Sprint animation
        bool isSprinting =
            isMoving && player.IsSprinting;

        // Stealth animation
        bool isStealthing =
            isMoving && player.IsStealthing;

        // Update Animator parameters
        animator.SetBool("IsMoving", isMoving);
        animator.SetBool("IsSprinting", isSprinting);
        animator.SetBool("IsStealthing", isStealthing);
    }
}
