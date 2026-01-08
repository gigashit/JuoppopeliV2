using UnityEngine;
using UnityEngine.InputSystem;

public class FPSController : MonoBehaviour
{
    [Header("References")]
    public CharacterController controller;
    public Camera playerCamera;

    [Header("Movement Settings")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 8f;
    public float jumpHeight = 1.5f;
    public float gravity = -9.81f;

    [Header("Mouse Look")]
    public float mouseSensitivity = 1f;

    [Header("State")]
    public bool controlsEnabled = true;

    private Vector2 moveInput;
    private Vector2 lookInput;
    private bool sprintInput;
    private bool jumpInput;

    private float xRotation;
    private Vector3 velocity;
    private bool isGrounded;

    private void Start()
    {
        if (controller == null)
            controller = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        if (!controlsEnabled)
            return;

        HandleMouseLook();
        HandleMovement();
    }

    // --------------------------
    // Events from PlayerInput
    // --------------------------

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        lookInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.started)
            jumpInput = true;
        if (context.canceled)
            jumpInput = false;
    }

    public void OnSprint(InputAction.CallbackContext context)
    {
        if (context.started)
            sprintInput = true;
        if (context.canceled)
            sprintInput = false;
    }

    // --------------------------
    // Mouse Look
    // --------------------------

    void HandleMouseLook()
    {
        float mouseX = lookInput.x * mouseSensitivity;
        float mouseY = lookInput.y * mouseSensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 85f);

        playerCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    // --------------------------
    // Movement
    // --------------------------

    void HandleMovement()
    {
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
            velocity.y = -2f;

        float speed = sprintInput ? sprintSpeed : walkSpeed;

        Vector3 move =
            transform.right * moveInput.x +
            transform.forward * moveInput.y;

        controller.Move(move * speed * Time.deltaTime);

        if (jumpInput && isGrounded)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    // --------------------------
    // Public API
    // --------------------------

    public void FreezeControls()
    {
        controlsEnabled = false;
        velocity.y = 0f;
        Cursor.lockState = CursorLockMode.None;
    }

    public void UnfreezeControls()
    {
        controlsEnabled = true;
        Cursor.lockState = CursorLockMode.Locked;
    }
}
