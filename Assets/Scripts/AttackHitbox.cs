using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    public int damage = 20;
    public string targetTag = "Enemy"; // "Enemy" para el Player, "Player" para enemigos
    private Collider2D hitbox;

    void Awake()
    {
        hitbox = GetComponent<Collider2D>();
        hitbox.enabled = false; // desactivado al inicio
    }

    public void EnableHitbox()
    {
        hitbox.enabled = true;
    }

    public void DisableHitbox()
    {
        hitbox.enabled = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(targetTag))
        {
            if (targetTag == "Enemy")
            {
                other.GetComponent<EnemyHealth>()?.TakeDamage(damage);
            }
            else if (targetTag == "Player")
            {
                other.GetComponent<PlayerHealth>()?.TakeDamage(damage);
            }
        }
    }
}
