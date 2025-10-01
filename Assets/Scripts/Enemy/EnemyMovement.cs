using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyMovement : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float stoppingDistance = 1.2f;

    private Transform player;
    private Rigidbody2D rb;
    private Animator animator;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void FixedUpdate()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        Vector2 direction = Vector2.zero;

        if (distance > stoppingDistance)
        {
            // moverse hacia el jugador
            direction = (player.position - transform.position).normalized;
            rb.MovePosition(rb.position + direction * moveSpeed * Time.fixedDeltaTime);
        }

        // velocidad para el Blend Tree (idle vs walk)
        animator.SetFloat("Speed", direction.sqrMagnitude);
    }
}

