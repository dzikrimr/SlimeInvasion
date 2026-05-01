using UnityEngine;

public class EnemyDamagePlayer : MonoBehaviour
{
    public int damage = 1;

    private bool isDamaging = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        if (isDamaging) return;

        Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
        PlayerHealth playerHealth = collision.gameObject.GetComponent<PlayerHealth>();

        if (playerRb == null || playerHealth == null) return;

        bool playerIsFalling = playerRb.linearVelocity.y < -0.1f;
        bool playerAboveEnemy = collision.transform.position.y > transform.position.y + 0.5f;

        if (playerIsFalling && playerAboveEnemy)
            return;

        bool hitFromSide = false;
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (Mathf.Abs(contact.normal.x) > 0.5f)
            {
                hitFromSide = true;
                break;
            }
        }

        if (hitFromSide)
        {
            isDamaging = true;
            playerHealth.TakeDamage(damage);
            Invoke(nameof(ResetDamageFlag), 0.3f);
        }
    }

    private void ResetDamageFlag()
    {
        isDamaging = false;
    }
}
