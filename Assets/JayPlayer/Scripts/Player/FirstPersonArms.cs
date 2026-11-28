
using UnityEngine;

public class FirstPersonArms : MonoBehaviour
{
    [Header("Arm References")]
    public Transform leftArmPivot;
    public Transform rightArmPivot;

    [Header("Walk Settings")]
    public float walkSwingAngle = 9f;
    public float walkSwingSpeed = 8f;

    [Header("Sprint Settings")]
    public float sprintSwingAngle = 16f;
    public float sprintSwingSpeed = 13f;

    [Header("Stealth Settings")]
    public float stealthSwingAngle = 2f;
    public float stealthSwingSpeed = 3f;

    [Header("Animation Settings")]
    public float smoothSpeed = 10f;

    private PlayerController player;
    private CharacterController controller;

    private Quaternion leftOriginalRotation;
    private Quaternion rightOriginalRotation;

    private float swingTimer = 0f;

    void Start()
    {
        // Get Player components from parent
        player = GetComponentInParent<PlayerController>();
        controller = GetComponentInParent<CharacterController>();

        // Save original arm rotations
        if (leftArmPivot != null)
            leftOriginalRotation = leftArmPivot.localRotation;

        if (rightArmPivot != null)
            rightOriginalRotation = rightArmPivot.localRotation;
    }

    void LateUpdate()
    {
        if (player == null || controller == null ||
            leftArmPivot == null || rightArmPivot == null)
            return;

        // Check actual horizontal movement
        Vector3 velocity = controller.velocity;
        velocity.y = 0f;

        bool isMoving =
            controller.isGrounded &&
            velocity.sqrMagnitude > 0.04f;

        // Default walking animation settings
        float swingAngle = walkSwingAngle;
        float swingSpeed = walkSwingSpeed;

        // Sprint animation
        if (player.IsSprinting)
        {
            swingAngle = sprintSwingAngle;
            swingSpeed = sprintSwingSpeed;
        }
        // Stealth animation
        else if (player.IsStealthing)
        {
            swingAngle = stealthSwingAngle;
            swingSpeed = stealthSwingSpeed;
        }

        float currentAngle = 0f;

        if (isMoving)
        {
            // Update animation timer
            swingTimer += Time.deltaTime * swingSpeed;

            // Calculate swinging angle
            currentAngle =
                Mathf.Sin(swingTimer) * swingAngle;
        }

        // Left arm swings forward
        Quaternion leftTarget =
            leftOriginalRotation *
            Quaternion.Euler(currentAngle, 0f, 0f);

        // Right arm swings in the opposite direction
        Quaternion rightTarget =
            rightOriginalRotation *
            Quaternion.Euler(-currentAngle, 0f, 0f);

        // Smooth animation
        float t = Mathf.Clamp01(
            Time.deltaTime * smoothSpeed
        );

        leftArmPivot.localRotation =
            Quaternion.Slerp(
                leftArmPivot.localRotation,
                leftTarget,
                t
            );

        rightArmPivot.localRotation =
            Quaternion.Slerp(
                rightArmPivot.localRotation,
                rightTarget,
                t
            );
    }
}
