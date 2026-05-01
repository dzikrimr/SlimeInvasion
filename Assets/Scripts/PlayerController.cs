using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 7f;

    private float moveInput;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator anim;
    private PlayerControls controls;
    private PlayerHealth playerHealth;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        playerHealth = GetComponent<PlayerHealth>();

        controls = new PlayerControls();
        controls.Gameplay.Jump.performed += context => Melompat();
    }

    private void OnEnable()
    {
        controls.Enable();
    }

    private void OnDisable()
    {
        controls.Disable();
    }

    private void Update()
    {
        if (GameManager.instance != null && GameManager.instance.isGamePaused)
            return;

        moveInput = controls.Gameplay.Move.ReadValue<Vector2>().x;

        if (moveInput > 0)
            spriteRenderer.flipX = false;
        else if (moveInput < 0)
            spriteRenderer.flipX = true;

        bool isWalking = Mathf.Abs(moveInput) > 0f;
        anim.SetBool("isWalking", isWalking);

        bool isGrounded = Mathf.Abs(rb.linearVelocity.y) < 0.001f;
        anim.SetBool("isJumping", !isGrounded);
    }

    private void FixedUpdate()
    {
        if (GameManager.instance != null && GameManager.instance.isGamePaused)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }

        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    private void Melompat()
    {
        if (GameManager.instance != null && GameManager.instance.isGamePaused)
            return;

        if (Mathf.Abs(rb.linearVelocity.y) < 0.001f)
        {
            rb.AddForce(new Vector2(0, jumpForce), ForceMode2D.Impulse);
        }
    }
}
