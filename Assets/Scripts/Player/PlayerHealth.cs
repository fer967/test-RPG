using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Player Stats")]
    public int maxHealth = 10;
    public int CurrentHealth { get; private set; }

    private Animator animator;
    private Collider2D playerCollider;
    private bool isDead = false;

    void Start()
    {
        CurrentHealth = maxHealth;
        animator = GetComponent<Animator>();
        playerCollider = GetComponent<Collider2D>();

        UpdateUI();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        CurrentHealth -= damage;
        if (CurrentHealth < 0) CurrentHealth = 0;

        UpdateUI();

        if (CurrentHealth <= 0)
        {
            Die();
        }
        else
        {
            animator.SetTrigger("Hit");
        }
    }

    public void Heal(int amount)
    {
        if (isDead) return;

        CurrentHealth += amount;
        if (CurrentHealth > maxHealth) CurrentHealth = maxHealth;

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.UpdateHealthUI(CurrentHealth, maxHealth);
    }

    private void Die()
    {
        isDead = true;

        if (playerCollider != null)
            playerCollider.enabled = false;

        animator.SetTrigger("Die");

        Invoke(nameof(RestartLevel), 2f);
    }

    private void RestartLevel()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.RestartLevel();
    }
}


