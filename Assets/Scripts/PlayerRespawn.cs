using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public Transform respawnPoint;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void RespawnPlayer()
    {
        transform.position = respawnPoint.position;
        rb.linearVelocity = Vector2.zero;
    }
}