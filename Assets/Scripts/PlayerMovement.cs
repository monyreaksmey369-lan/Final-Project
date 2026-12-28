using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float jumpHeight = 1.1f;
    public float gravity = 18f;
    public float fallGravity = 24f;
    public float jumpCutMultiplier = 2f;
    public float groundAcceleration = 12f;
    public float airAcceleration = 6f;
    public float coyoteTime = 0.12f;
    public float jumpBufferTime = 0.12f;

    private CharacterController controller;
    private float verticalVelocity;
    private Vector3 horizontalVelocity;
    private float coyoteCounter;
    private float jumpBufferCounter;
    private float footstepTimer;

    void Start() => controller = GetComponent<CharacterController>();

    void Update()
    {
        if (KeypadUI.IsOpen || KeypadUI.WasClosedThisFrame) return;

        float h = Input.GetAxis("Horizontal"); // A, D
        float v = Input.GetAxis("Vertical");   // W, S
        float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

        Vector3 targetVelocity = transform.right * h + transform.forward * v;
        if (targetVelocity.sqrMagnitude > 1f)
            targetVelocity.Normalize();
        targetVelocity *= speed;

        float acceleration = controller.isGrounded ? groundAcceleration : airAcceleration;
        horizontalVelocity = Vector3.Lerp(
            horizontalVelocity,
            targetVelocity,
            1f - Mathf.Exp(-acceleration * Time.deltaTime)
        );

        if (controller.isGrounded)
        {
            if (verticalVelocity < 0)
                verticalVelocity = -2f;

            coyoteCounter = coyoteTime;
        }
        else
        {
            coyoteCounter -= Time.deltaTime;
        }

        if (Input.GetKeyDown(KeyCode.Space))
            jumpBufferCounter = jumpBufferTime;
        else
            jumpBufferCounter -= Time.deltaTime;

        if (jumpBufferCounter > 0f && coyoteCounter > 0f)
        {
            verticalVelocity = Mathf.Sqrt(2f * gravity * jumpHeight);
            coyoteCounter = 0f;
            jumpBufferCounter = 0f;
        }

        if (!controller.isGrounded)
        {
            if (verticalVelocity > 0f && !Input.GetKey(KeyCode.Space))
                verticalVelocity += -gravity * jumpCutMultiplier * Time.deltaTime;
            else
                verticalVelocity += -(verticalVelocity > 0f ? gravity : fallGravity) * Time.deltaTime;
        }

        Vector3 move = horizontalVelocity;
        move.y = verticalVelocity;
        controller.Move(move * Time.deltaTime);

        if (controller.isGrounded && horizontalVelocity.magnitude > 0.5f)
        {
            footstepTimer -= Time.deltaTime;
            if (footstepTimer <= 0f)
            {
                bool isRunning = Input.GetKey(KeyCode.LeftShift);
                FullSoundGhostTestController.BroadcastSound(
                    transform.position,
                    isRunning ? 0.55f : 0.28f
                );
                footstepTimer = isRunning ? 0.38f : 0.58f;
            }
        }
        else
        {
            footstepTimer = 0f;
        }
    }
}