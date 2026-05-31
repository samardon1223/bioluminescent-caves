using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class SimplePlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 10f;
    public float gravity = -20f;
    public float jumpHeight = 2f;

    [Header("Camera Settings")]
    public Transform playerCamera;
    public float mouseSensitivity = 200f;

    private float xRotation = 0f;
    private CharacterController controller;
    private Vector3 velocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // Locks the mouse to the center of the screen and hides it
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // --- 1. MOUSE LOOK ---
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        // Calculate up/down rotation and clamp it so you don't break your neck looking backwards
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // Apply up/down rotation to the camera
        playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Apply left/right rotation to the entire player body
        transform.Rotate(Vector3.up * mouseX);


        // --- 2. MOVEMENT ---
        bool isGrounded = controller.isGrounded;

        // Keep a small downward force when grounded to prevent bouncing down stairs
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // Get WASD / Arrow Key input
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // Move the character based on where they are looking
        Vector3 move = transform.right * x + transform.forward * z;
        controller.Move(move * speed * Time.deltaTime);


        // --- 3. JUMPING & GRAVITY ---
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}