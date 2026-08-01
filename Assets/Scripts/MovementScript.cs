using UnityEngine;
using UnityEngine.InputSystem; // Required for the New Input System

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Animator animator;
    private Vector2 lastDirection = Vector2.down;

    private void Awake()
    {
        // Get the Rigidbody2D component attached to the player
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
    }

    // This method is called by the Player Input component
    public void OnMove(InputValue value)
    {
        // Read the Vector2 input value (X and Y coordinates)
        moveInput = value.Get<Vector2>();
    }

    private void FixedUpdate()
    {
        // Apply velocity to the Rigidbody2D for smooth, physics-based movement
        rb.linearVelocity = new Vector2(moveInput.x * moveSpeed, moveInput.y * moveSpeed);

        if (moveInput != Vector2.zero)
        {

            lastDirection = moveInput;

            animator.SetFloat("Horizontal", moveInput.x);
            animator.SetFloat("Vertical", moveInput.y);

        }

        animator.SetBool("IsMoving", moveInput != Vector2.zero);
        animator.SetFloat("LastVertical", lastDirection.y);
        animator.SetFloat("LastHorizontal", lastDirection.x);

    }
}
