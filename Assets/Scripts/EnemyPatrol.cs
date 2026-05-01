using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 2f;

    [Header("Chase Settings")]
    public float chaseDistance = 5f;
    public Transform player;

    [Header("Check Points")]
    public Transform groundCheck;
    public Transform wallCheck;

    [Header("Check Radius")]
    public float groundCheckRadius = 0.2f;
    public float wallCheckRadius = 0.2f;

    [Header("Ground Layer")]
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private bool isChasing = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        float distance = Vector2.Distance(transform.position, player.position);

        isChasing = distance < chaseDistance;

        bool groundDetected = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        bool wallDetected = Physics2D.OverlapCircle(
            wallCheck.position,
            wallCheckRadius,
            groundLayer
        );

        if (!groundDetected || wallDetected)
        {
            StopMoving();
        }
    }

    private void FixedUpdate()
    {
        if (isChasing)
        {
            ChasePlayer();
        }
        else
        {
            StopMoving();
        }
    }

    private void ChasePlayer()
    {
        float direction = Mathf.Sign(player.position.x - transform.position.x);

        rb.linearVelocity = new Vector2(direction * moveSpeed, rb.linearVelocity.y);

        if ((direction > 0 && transform.localScale.x < 0) ||
            (direction < 0 && transform.localScale.x > 0))
        {
            Flip();
        }
    }

    private void StopMoving()
    {
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }

    private void Flip()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}