using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    private int currentHealth;

    public Image[] hearts;
    public Sprite fullHeart;
    public Sprite emptyHeart;

    public GameObject gameOverPanel;

    private Animator anim;
    private bool canTakeDamage = true;
    private Collider2D col;

    private void Start()
    {
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();
        col = GetComponent<Collider2D>();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        UpdateHeartsUI();
    }

    public void TakeDamage(int damage)
    {
        if (!canTakeDamage) return;

        currentHealth -= damage;

        if (currentHealth < 0)
            currentHealth = 0;

        if (anim != null)
            anim.SetTrigger("hit");

        UpdateHeartsUI();

        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            canTakeDamage = false;
            Invoke(nameof(ResetDamageFlag), 0.5f);
        }
    }

    private void ResetDamageFlag()
    {
        canTakeDamage = true;
        if (anim != null)
            anim.ResetTrigger("hit");
    }

    public void ResetHealth()
    {
        currentHealth = maxHealth;

        canTakeDamage = false;
        col.enabled = false;

        UpdateHeartsUI();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        Time.timeScale = 1f;

        Invoke(nameof(EnableDamage), 1f);
        Invoke(nameof(EnableCollider), 1f);
    }

    private void EnableDamage()
    {
        canTakeDamage = true;
    }

    private void EnableCollider()
    {
        col.enabled = true;
    }

    private void UpdateHeartsUI()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < currentHealth)
                hearts[i].sprite = fullHeart;
            else
                hearts[i].sprite = emptyHeart;
        }
    }

    private void Die()
    {
        if (GameManager.instance != null)
        {
            GameManager.instance.GameOver();
        }
        else
        {
            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);

            Time.timeScale = 0f;
        }
    }
}