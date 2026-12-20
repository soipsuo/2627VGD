using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class GravityPlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 7f;
    public float groundDrag = 5f;

    public float jumpForce = 12f;
    public float jumpCooldown = 0.25f;
    public float airMultiplier = 0.4f;
    bool readyToJump;

    [Header("Keybinds")]
    public KeyCode jumpKey = KeyCode.Space;

    [Header("Ground Check")]
    public float playerHeight = 2f;
    public LayerMask whatIsGround = ~0;
    bool grounded;

    [Header("Mouse Look")]
    public Transform playerCamera;
    public float lookSpeed = 2f;
    public float lookXLimit = 80f;
    float rotationX;

    float horizontalInput;
    float verticalInput;
    Vector3 moveDirection;
    Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        readyToJump = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {

        grounded = Physics.Raycast(transform.position, -transform.up, playerHeight * 0.5f + 0.3f, whatIsGround);

        MyInput();
        MouseLook();
        SpeedControl();

        rb.linearDamping = grounded ? groundDrag : 0f;
    }

    private void FixedUpdate()
    {
        MovePlayer();
    }

    private void MouseLook()
    {

        transform.rotation *= Quaternion.Euler(0f, Input.GetAxis("Mouse X") * lookSpeed, 0f);

        rotationX = Mathf.Clamp(rotationX - Input.GetAxis("Mouse Y") * lookSpeed, -lookXLimit, lookXLimit);
        if (playerCamera != null)
            playerCamera.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
    }

    private void MyInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");

        if (Input.GetKey(jumpKey) && readyToJump && grounded)
        {
            readyToJump = false;
            Jump();
            Invoke(nameof(ResetJump), jumpCooldown);
        }
    }

    private void MovePlayer()
    {

        moveDirection = transform.forward * verticalInput + transform.right * horizontalInput;

        if (grounded)
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);
        else
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f * airMultiplier, ForceMode.Force);
    }

    private void SpeedControl()
    {
        Vector3 up = transform.up;
        Vector3 vel = rb.linearVelocity;

        Vector3 verticalVel = Vector3.Dot(vel, up) * up;
        Vector3 flatVel = vel - verticalVel;

        if (flatVel.magnitude > moveSpeed)
            rb.linearVelocity = flatVel.normalized * moveSpeed + verticalVel;
    }

    private void Jump()
    {
        Vector3 up = transform.up;

        Vector3 vel = rb.linearVelocity;
        rb.linearVelocity = vel - Vector3.Dot(vel, up) * up;

        rb.AddForce(up * jumpForce, ForceMode.Impulse);
    }

    private void ResetJump()
    {
        readyToJump = true;
    }
}
