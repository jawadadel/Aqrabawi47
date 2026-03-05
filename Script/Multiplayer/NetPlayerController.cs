using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))]
public class NetPlayerController : NetworkBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 8f;
    public float jumpHeight = 1.5f;
    public float gravity = -20f;

    [Header("Look")]
    public Transform cameraRoot;              // Drag PlayerCamera (or a pivot) here
    public float mouseSensitivity = 2f;
    public float pitchMin = -80f;
    public float pitchMax = 80f;

    [Header("Enable control only in this scene")]
    public string gameplaySceneName = "SampleScene";

    private CharacterController controller;
    private float yVelocity;
    private float pitch;

    // Enables controls only when in gameplay scene
    private bool controlsEnabled = false;

    // NEW: If true, we freeze camera look but still allow movement
    private bool lookBlocked = false;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    public override void OnNetworkSpawn()
    {
        if (!IsOwner) return;

        // Start with controls OFF so the menu doesn't get hijacked
        SetControls(false);

        // Enable only in gameplay scene
        SceneManager.sceneLoaded += OnSceneLoaded;
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    public override void OnNetworkDespawn()
    {
        if (IsOwner)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!IsOwner) return;

        bool inGameplay = scene.name == gameplaySceneName;
        SetControls(inGameplay);

        // If look is blocked (inventory open), keep cursor unlocked even in gameplay
        if (lookBlocked)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void SetControls(bool on)
    {
        controlsEnabled = on;

        // Cursor: lock only if in gameplay AND look not blocked
        if (on && !lookBlocked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    /// <summary>
    /// Call this from Inventory UI: blocks camera look but still allows movement.
    /// If showCursor is true, it will manage cursor lock/visibility.
    /// </summary>
    public void SetLookBlocked(bool blocked, bool showCursor = true)
    {
        lookBlocked = blocked;

        if (!showCursor) return;

        if (blocked)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            // Re-lock cursor only if we're actually in gameplay
            if (controlsEnabled)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
    }

    void Update()
    {
        if (!IsOwner) return;
        if (!controlsEnabled) return;

        // Look only if not blocked
        if (!lookBlocked)
            Look();

        // Movement always works (even when inventory is open)
        Move();
    }

    void Look()
    {
        if (cameraRoot == null) return;

        float mx = Input.GetAxis("Mouse X") * mouseSensitivity;
        float my = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // yaw
        transform.Rotate(0f, mx, 0f);

        // pitch
        pitch -= my;
        pitch = Mathf.Clamp(pitch, pitchMin, pitchMax);
        cameraRoot.localEulerAngles = new Vector3(pitch, 0f, 0f);
    }

    void Move()
    {
        float speed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = (transform.right * x + transform.forward * z) * speed;

        // Ground stick
        if (controller.isGrounded && yVelocity < 0f)
            yVelocity = -2f;

        // Jump
        if (Input.GetButtonDown("Jump") && controller.isGrounded)
            yVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

        // Gravity
        yVelocity += gravity * Time.deltaTime;

        Vector3 velocity = Vector3.up * yVelocity;

        controller.Move((move + velocity) * Time.deltaTime);
    }
}