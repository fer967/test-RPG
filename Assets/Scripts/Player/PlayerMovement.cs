using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Rigidbody2D rb;
    public Animator animator;

    private Vector2 movement;

    public void OnMove(InputAction.CallbackContext context)
    {
        movement = context.ReadValue<Vector2>();
        
        bool isMoving = movement.sqrMagnitude > 0.01f;
        animator.SetBool("isMoving", isMoving);
        animator.SetFloat("Speed", movement.sqrMagnitude);

        // Muy importante: siempre actualizar MoveX/Y aunque el vector sea cero
        animator.SetFloat("MoveX", movement.x);
        animator.SetFloat("MoveY", movement.y);
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
        if (movement.x < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1); // mirando a la izquierda
        }
        else if (movement.x > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);  // mirando a la derecha
        }

    }
}

