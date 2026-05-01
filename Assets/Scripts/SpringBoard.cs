using UnityEngine;

public class SpringBoard : MonoBehaviour
{
    [Header("Settings")]
    public float bounceForce = 10f; 
    private Animator anim;

    void Awake()
    {
        anim = GetComponent<Animator>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();

            if (rb != null)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);

                rb.AddForce(Vector2.up * bounceForce, ForceMode2D.Impulse);

                if (anim != null)
                {
                    anim.SetTrigger("bounce");
                }
            }
        }
    }
}