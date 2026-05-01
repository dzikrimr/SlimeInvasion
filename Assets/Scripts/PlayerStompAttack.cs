using UnityEngine;

public class PlayerStompAttack : MonoBehaviour
{
    public float bounceForce = 6f;
    public float stompCheckDistance = 0.8f; 

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Enemy")) return;

        bool isFalling = rb.linearVelocity.y < -0.1f;

        float verticalDistance = transform.position.y - collision.transform.position.y;
        bool isAboveEnemy = verticalDistance > 0f && verticalDistance < stompCheckDistance;

        bool hitFromAbove = false;
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.3f)
            {
                hitFromAbove = true;
                break;
            }
        }

        if (hitFromAbove && (isFalling || verticalDistance > 0))
        {
            Destroy(collision.gameObject);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, bounceForce);
        }
    }
}
