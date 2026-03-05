using Unity.Cinemachine;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Player Stats")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;

    private Rigidbody2D rb;
    private PlayerInputHandler playerInputHandler;
    private float horizontalInput;
    private bool isGrounded;
    private bool canJump;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        playerInputHandler = PlayerInputHandler.Instance;
    }

    private void Update()
    {
        horizontalInput = playerInputHandler.MoveInput.x;

        canJump = playerInputHandler.JumpInput && isGrounded;
    }

    private void FixedUpdate()
    {
        ApplyMovement();
        if (canJump)
        {
            ApplyJump();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground")) { isGrounded = true; }
    }

    private void ApplyMovement()
    {
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
    }

    void ApplyJump()
    {
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        isGrounded = false;
        canJump = false;
    }
}
