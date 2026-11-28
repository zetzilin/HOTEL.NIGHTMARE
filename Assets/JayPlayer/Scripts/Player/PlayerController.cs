
using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 3.5f;
    public float gravity = -9.81f;

    [Header("Mouse Settings")]
    public float mouseSensitivity = 0.12f;
    public Camera playerCamera;

    [Header("Sprint Settings")]
    public float sprintSpeed = 6f;
    public float sprintDuration = 2.5f;
    public float sprintCooldown = 6f;

    [Header("Stealth Settings")]
    public float stealthSpeed = 1.5f;
    public float stealthDuration = 5f;
    public float stealthCooldown = 8f;

    [Header("Noise Settings")]
    public float walkNoiseRadius = 3f;
    public float sprintNoiseRadius = 10f;
    public float stealthNoiseRadius = 0.8f;

    public float walkStepInterval = 0.55f;
    public float sprintStepInterval = 0.3f;
    public float stealthStepInterval = 0.9f;

    public bool showNoiseInConsole = true;

    private CharacterController controller;
    private float verticalVelocity;
    private float cameraRotationX = 0f;

    // Sprint variables
    private float sprintEndTime = 0f;
    private float sprintReadyTime = 0f;

    // Stealth variables
    private float stealthEndTime = 0f;
    private float stealthReadyTime = 0f;

    // Footstep timer
    private float footstepTimer = 0f;

    // Noise strength for UI (0 to 1)
    public float NoiseLevel { get; private set; }

    // Event for enemy AI
    public static event Action<Vector3, float> NoiseGenerated;

    public bool IsSprinting
    {
        get { return Time.time < sprintEndTime; }
    }

    public bool IsStealthing
    {
        get { return Time.time < stealthEndTime; }
    }

    public float SprintCooldownRemaining
    {
        get
        {
            if (IsSprinting)
                return 0f;

            return Mathf.Max(0f, sprintReadyTime - Time.time);
        }
    }

    public float StealthCooldownRemaining
    {
        get
        {
            if (IsStealthing)
                return 0f;

            return Mathf.Max(0f, stealthReadyTime - Time.time);
        }
    }

    void Start()
    {
        controller = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleAbilities();
        PlayerMovement();
        MouseLook();
    }

    void HandleAbilities()
    {
        if (Keyboard.current == null)
            return;

        // Activate Sprint
        if (Keyboard.current.leftShiftKey.wasPressedThisFrame)
        {
            if (!IsSprinting && !IsStealthing &&
                Time.time >= sprintReadyTime)
            {
                sprintEndTime = Time.time + sprintDuration;
                sprintReadyTime = sprintEndTime + sprintCooldown;

                Debug.Log("Sprint Activated!");
            }
        }

        // Activate Stealth
        if (Keyboard.current.leftCtrlKey.wasPressedThisFrame)
        {
            if (!IsStealthing && !IsSprinting &&
                Time.time >= stealthReadyTime)
            {
                stealthEndTime = Time.time + stealthDuration;
                stealthReadyTime = stealthEndTime + stealthCooldown;

                Debug.Log("Stealth Activated!");
            }
        }
    }

    void PlayerMovement()
    {
        if (Keyboard.current == null)
            return;

        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.wKey.isPressed)
            vertical += 1f;

        if (Keyboard.current.sKey.isPressed)
            vertical -= 1f;

        if (Keyboard.current.aKey.isPressed)
            horizontal -= 1f;

        if (Keyboard.current.dKey.isPressed)
            horizontal += 1f;

        Vector3 moveDirection =
            transform.right * horizontal +
            transform.forward * vertical;

        moveDirection = Vector3.ClampMagnitude(
            moveDirection, 1f
        );

        float currentSpeed = moveSpeed;

        if (IsSprinting)
        {
            currentSpeed = sprintSpeed;
        }
        else if (IsStealthing)
        {
            currentSpeed = stealthSpeed;
        }

        // Gravity
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 movement =
            moveDirection * currentSpeed +
            Vector3.up * verticalVelocity;

        controller.Move(movement * Time.deltaTime);

        // Check actual movement after collision
        Vector3 horizontalVelocity = controller.velocity;
        horizontalVelocity.y = 0f;

        bool isMoving =
            controller.isGrounded &&
            horizontalVelocity.sqrMagnitude > 0.01f;

        UpdateNoise(isMoving);
    }

    void UpdateNoise(bool isMoving)
    {
        // No footsteps while standing still
        if (!isMoving)
        {
            NoiseLevel = 0f;
            footstepTimer = 0f;
            return;
        }

        float noiseRadius = walkNoiseRadius;
        float stepInterval = walkStepInterval;

        // Determine noise from player state
        if (IsSprinting)
        {
            NoiseLevel = 1f;
            noiseRadius = sprintNoiseRadius;
            stepInterval = sprintStepInterval;
        }
        else if (IsStealthing)
        {
            NoiseLevel = 0.1f;
            noiseRadius = stealthNoiseRadius;
            stepInterval = stealthStepInterval;
        }
        else
        {
            NoiseLevel = 0.4f;
        }

        // Generate footsteps at intervals
        footstepTimer += Time.deltaTime;

        if (footstepTimer >= stepInterval)
        {
            footstepTimer = 0f;

            // Notify enemy AI
            NoiseGenerated?.Invoke(
                transform.position,
                noiseRadius
            );

            // Temporary debugging
            if (showNoiseInConsole)
            {
                Debug.Log(
                    "Footstep | Noise Level: " +
                    (NoiseLevel * 100f) + "%" +
                    " | Hearing Radius: " +
                    noiseRadius + "m"
                );
            }
        }
    }

    void MouseLook()
    {
        if (Mouse.current == null || playerCamera == null)
            return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        float mouseX = mouseDelta.x * mouseSensitivity;
        float mouseY = mouseDelta.y * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);

        cameraRotationX -= mouseY;

        cameraRotationX = Mathf.Clamp(
            cameraRotationX, -80f, 80f
        );

        playerCamera.transform.localRotation =
            Quaternion.Euler(cameraRotationX, 0f, 0f);
    }
}
