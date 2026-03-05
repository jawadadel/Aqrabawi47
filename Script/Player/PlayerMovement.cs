using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovementNewInput : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 6f;
    public float sprintSpeed = 9f;

    [Header("Jump")]
    public float jumpHeight = 1.5f;

    [Header("Gravity Feel")]
    public float gravity = -30f;          // base gravity (more negative = stronger)
    public float fallMultiplier = 2.5f;   // faster falling
    public float lowJumpMultiplier = 2f;  // shorter jump if you tap jump

    [Header("Look")]
    public Camera playerCamera;
    public float mouseSensitivity = 2f;
    public float maxLookAngle = 85f;

    [Header("Ground Check")]
    public Transform groundCheck;         
    public float groundDistance = 0.25f;
    public LayerMask groundMask = ~0;

    private CharacterController controller;
    private float xRotation;
    private Vector3 velocity;
    private bool isGrounded;

    void Awake()
    {
        controller = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleLook();
        HandleMovement();
        ApplyGravityAndJump();
    }

    void HandleLook()
    {
        if (!playerCamera) return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue() * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseDelta.y;
        xRotation = Mathf.Clamp(xRotation, -maxLookAngle, maxLookAngle);

        playerCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseDelta.x);
    }

    void HandleMovement()
    {
        // Ground check
        if (groundCheck != null)
            isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        else
            isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0f)
            velocity.y = -2f;

        // WASD input (New Input System)
        float x = 0f;
        float z = 0f;

        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.aKey.isPressed) x -= 1f;
            if (kb.dKey.isPressed) x += 1f;
            if (kb.wKey.isPressed) z += 1f;
            if (kb.sKey.isPressed) z -= 1f;
        }

        Vector3 move = (transform.right * x + transform.forward * z);
        if (move.sqrMagnitude > 1f) move.Normalize();

        bool sprinting = kb != null && kb.leftShiftKey.isPressed;
        float speed = sprinting ? sprintSpeed : walkSpeed;

        controller.Move(move * speed * Time.deltaTime);
    }

    void ApplyGravityAndJump()
    {
        var kb = Keyboard.current;
        bool jumpPressed = kb != null && kb.spaceKey.wasPressedThisFrame;
        bool jumpHeld = kb != null && kb.spaceKey.isPressed;

        // Jump
        if (jumpPressed && isGrounded)
        {
            // v = sqrt(h * -2g)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // Better gravity feel:
        // - Falling: apply fallMultiplier (faster drop)
        // - Rising but jump not held: apply lowJumpMultiplier (short hop)
        if (velocity.y < 0f)
        {
            velocity.y += gravity * fallMultiplier * Time.deltaTime;
        }
        else if (velocity.y > 0f && !jumpHeld)
        {
            velocity.y += gravity * lowJumpMultiplier * Time.deltaTime;
        }
        else
        {
            velocity.y += gravity * Time.deltaTime;
        }

        controller.Move(velocity * Time.deltaTime);
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundDistance);
    }
}