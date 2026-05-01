using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        if (GameManager.instance != null)
        {
            GameManager.instance.CollectKey();
        }

        Destroy(gameObject);
    }
}
