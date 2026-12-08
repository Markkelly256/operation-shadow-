using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMotor : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 3.5f;
    [SerializeField] private float sprintSpeed = 5.5f;
    [SerializeField] private float jumpHeight = 1.1f;
    [SerializeField] private float gravity = -20f;

    private CharacterController controller;
    private Vector2 moveInput;
    private float verticalVelocity;
    private bool sprintHeld;
    private bool jumpQueued;

    public void SetMoveInput(Vector2 value) => moveInput = Vector2.ClampMagnitude(value, 1f);
    public void SetSprint(bool held) => sprintHeld = held;
    public void QueueJump() => jumpQueued = true;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        Vector2 keyboard = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (keyboard.sqrMagnitude > 0.001f) moveInput = Vector2.ClampMagnitude(keyboard, 1f);
        sprintHeld = Input.GetKey(KeyCode.LeftShift);
        if (Input.GetKeyDown(KeyCode.Space)) jumpQueued = true;
#endif
        if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;

        if (jumpQueued && controller.isGrounded)
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        jumpQueued = false;

        verticalVelocity += gravity * Time.deltaTime;
        float speed = sprintHeld ? sprintSpeed : walkSpeed;
        Vector3 horizontal = transform.right * moveInput.x + transform.forward * moveInput.y;
        Vector3 velocity = horizontal * speed;
        velocity.y = verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }
}
