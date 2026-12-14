// PlayerController.cs
// Nereye atanir: Player GameObject'i (CharacterController bilesenli).
// Main Camera bu objenin cocugu olmali; fare bakisi kameraya uygulanir.
// Tuslara gore: WASD hareket, Shift kosma, Space ziplama, fare bakisi kilitli.

using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Hareket")]
    public float walkSpeed = 3.5f;
    public float sprintSpeed = 6f;
    public float gravity = 18f;
    public float jumpForce = 5f;

    [Header("Fare Bakisi")]
    public float mouseSensitivity = 120f;
    public float pitchLimit = 80f;

    [Header("Kafa Sallanmasi (Head Bob)")]
    public float bobAmplitude = 0.06f;
    public float bobFrequency = 10f;
    public float sprintBobMultiplier = 1.6f;

    [Header("Kamera")]
    public Camera playerCamera; // Bos birakilirsa cocuktur kamerayi bulur

    private CharacterController controller;
    private float yaw;
    private float pitch;
    private float verticalVelocity;
    private float bobTimer;
    private Vector3 cameraBasePosition;
    private bool hasCameraBase;

    // GameManager oyun bitince false yapar; kontroller durur.
    public bool ControlsEnabled { get; set; }
    // MonsterAI duyma mesafesi icin bu iki bilgi kullanilir.
    public bool IsMoving { get; private set; }
    public bool IsSprinting { get; private set; }
    public float CurrentSpeed { get; private set; }

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        ControlsEnabled = true;
    }

    void Start()
    {
        if (playerCamera == null)
            playerCamera = GetComponentInChildren<Camera>();

        if (playerCamera != null)
        {
            cameraBasePosition = playerCamera.transform.localPosition;
            hasCameraBase = true;
        }

        yaw = transform.eulerAngles.y;
        LockCursor(); // Web Pointer Lock'un Unity karsiligi
    }

    void Update()
    {
        if (!ControlsEnabled)
        {
            IsMoving = false;
            IsSprinting = false;
            CurrentSpeed = 0f;
            return;
        }

        // Esc ile fare acildiysa tiklayinca tekrar kilitle
        if (Cursor.lockState != CursorLockMode.Locked && Input.GetMouseButtonDown(0))
            LockCursor();

        LookAround();
        MovePlayer();
    }

    void LookAround()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        yaw += mouseX;
        pitch = Mathf.Clamp(pitch - mouseY, -pitchLimit, pitchLimit);

        transform.rotation = Quaternion.Euler(0f, yaw, 0f); // etrafinda donme oyuncuya
        if (playerCamera != null)
            playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f); // yukari/asagi kameraya
    }

    void MovePlayer()
    {
        float horizontal = Input.GetAxisRaw("Horizontal"); // A / D
        float vertical = Input.GetAxisRaw("Vertical");     // W / S

        bool wantsSprint = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        IsMoving = horizontal != 0f || vertical != 0f;
        IsSprinting = wantsSprint && IsMoving;

        float speed = IsSprinting ? sprintSpeed : walkSpeed;
        CurrentSpeed = IsMoving ? speed : 0f;

        Vector3 move = transform.TransformDirection(new Vector3(horizontal, 0f, vertical));
        if (move.sqrMagnitude > 0.01f)
            move.Normalize();

        // Yercekimi ve ziplama
        if (controller.isGrounded)
        {
            verticalVelocity = -2f; // zeminde sabit tutar
            if (Input.GetKeyDown(KeyCode.Space))
                verticalVelocity = jumpForce;
        }
        else
        {
            verticalVelocity -= gravity * Time.deltaTime;
        }

        Vector3 velocity = move * speed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        UpdateHeadBob();
    }

    void UpdateHeadBob()
    {
        if (!hasCameraBase || playerCamera == null)
            return;

        if (IsMoving && controller.isGrounded)
        {
            float multiplier = IsSprinting ? sprintBobMultiplier : 1f;
            bobTimer += Time.deltaTime * bobFrequency * multiplier;
            float offsetY = Mathf.Sin(bobTimer) * bobAmplitude * multiplier;
            playerCamera.transform.localPosition = cameraBasePosition + Vector3.up * offsetY;
        }
        else
        {
            bobTimer = 0f;
            playerCamera.transform.localPosition =
                Vector3.Lerp(playerCamera.transform.localPosition, cameraBasePosition, Time.deltaTime * 8f);
        }
    }

    public void SetControlsEnabled(bool enabled)
    {
        ControlsEnabled = enabled;
        if (enabled)
            LockCursor();
        else
            UnlockCursor();
    }

    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
