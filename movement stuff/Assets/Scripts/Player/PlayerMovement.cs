using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.TextCore;

public class PlayerMovement : MonoBehaviour
{
    [Header("Player Stats")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float dashSpeed = 20f;
    [SerializeField] private float slamForce = 10f;

    [Header("Timings")]
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 0.6f;

    private Animator animator;
    private SpriteRenderer sprite;

    private float dashTimeRemaining;
    private float dashCooldownRemaining;
    private bool isDashing;
    private int dashDirection = 1;
    private float faceDirection = 1;

    private Rigidbody2D rb;
    private PlayerInputHandler playerInputHandler;
    private float horizontalInput;
    private bool isGrounded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        playerInputHandler = PlayerInputHandler.Instance;
    }

    private void Update()
    {
        Debug.Log($"MoveInput.x: {playerInputHandler.MoveInput.x}");

        horizontalInput = playerInputHandler.MoveInput.x;

        if (playerInputHandler.DashInput && dashCooldownRemaining <= 0 && !isDashing)
        {
            StartDash();
        }

        if (dashCooldownRemaining > 0)
        {
            dashCooldownRemaining -= Time.deltaTime;
        }

        if (isDashing)
        {
            dashTimeRemaining -= Time.deltaTime;
            if (dashTimeRemaining <= 0)
            {
                StopDash();
            }
        }

        FlipSprite();
        animator.SetFloat("Speed", Mathf.Abs(playerInputHandler.MoveInput.x));
    }

    private void FixedUpdate()
    {
        if (isDashing)
        {
            ApplyDash();
        }
        else
        {
            ApplyMovement();
        }

        if (playerInputHandler.JumpInput && isGrounded && !playerInputHandler.SlamInput)
        {
            ApplyJump();
        }
        
        if (playerInputHandler.SlamInput && !isGrounded && !playerInputHandler.JumpInput)
        {
            ApplySlam();
        }


    }

    private void FlipSprite()
    {
        if (playerInputHandler.MoveInput.x > 0.1f)
        {
            transform.localScale = new Vector3(1f, 1f, 1f);
            faceDirection = 1;
        }
        else if (playerInputHandler.MoveInput.x < -0.1f)
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);
            faceDirection = -1;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    private void StartDash()
    {
        isDashing = true;
        dashTimeRemaining = dashDuration;
        dashCooldownRemaining = dashCooldown;

        if (horizontalInput != 0)
        {
            dashDirection = horizontalInput > 0 ? 1 : -1;
        }
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
    }

    private void ApplyDash()
    {
        rb.linearVelocity = new Vector2(dashDirection * dashSpeed, rb.linearVelocity.y * 0.5f);
    }

    private void StopDash()
    {
        isDashing = false;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x * 0.5f, rb.linearVelocity.y);
    }

    private void ApplyMovement()
    {
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
    }

    private void ApplyJump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        isGrounded = false;
    }

    void ApplySlam()
    {
        rb.AddForce(Vector2.down * slamForce, ForceMode2D.Impulse);
    }
}