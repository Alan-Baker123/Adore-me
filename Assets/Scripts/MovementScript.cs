using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Speed Settings")]
    public float walkSpeed = 4f;
    public float sprintSpeed = 7f;
    public float currentSpeed;

    [Header("Input Actions")]
    public InputActionReference moveActionReference;   // Drag your Move Action asset here
    public InputActionReference sprintActionReference; // Drag your Sprint Action asset here

    [Header("Animation Parameters")]
    public string horizontalParam = "Horizontal";
    public string verticalParam = "Vertical";
    public string lastHorizontalParam = "LastHorizontal";
    public string lastVerticalParam = "LastVertical";
    public string isMovingBoolParam = "IsMoving";
    public string speedFloatParam = "Speed";

    private Vector2 movementInput;
    private Vector2 lastDirection = new Vector2(0f, -1f);
    private Rigidbody2D rb;
    private Animator anim;
    private bool isSprinting = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
    }

    private void OnEnable()
    {
        // Enable Move Action
        if (moveActionReference != null && moveActionReference.action != null)
        {
            moveActionReference.action.Enable();
        }

        // Enable and bind Sprint Action
        if (sprintActionReference != null && sprintActionReference.action != null)
        {
            sprintActionReference.action.performed += ctx => isSprinting = true;
            sprintActionReference.action.canceled += ctx => isSprinting = false;
            sprintActionReference.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (sprintActionReference != null && sprintActionReference.action != null)
        {
            sprintActionReference.action.performed -= ctx => isSprinting = true;
            sprintActionReference.action.canceled -= ctx => isSprinting = false;
        }
    }

    void Update()
    {
        // 1. Gather your input vector directly from the Input Action asset
        movementInput = GetMovementInput();

        // Toggle active speed based on the Input Action state
        currentSpeed = isSprinting ? sprintSpeed : walkSpeed;

        // Update Animator parameters
        if (anim != null)
        {
            bool isMoving = movementInput.sqrMagnitude > 0.001f;
            anim.SetBool(isMovingBoolParam, isMoving);

            if (isMoving)
            {
                // Force strict 4-way isometric direction vectors (-1, 0, 1)
                float animX = Mathf.Abs(movementInput.x) > Mathf.Abs(movementInput.y) ? Mathf.Sign(movementInput.x) : 0f;
                float animY = Mathf.Abs(movementInput.y) >= Mathf.Abs(movementInput.x) ? Mathf.Sign(movementInput.y) : 0f;

                anim.SetFloat(horizontalParam, animX);
                anim.SetFloat(verticalParam, animY);

                lastDirection = new Vector2(animX, animY);
            }
            else
            {
                anim.SetFloat(horizontalParam, 0f);
                anim.SetFloat(verticalParam, 0f);
            }

            anim.SetFloat(lastHorizontalParam, lastDirection.x);
            anim.SetFloat(lastVerticalParam, lastDirection.y);

            anim.SetFloat(speedFloatParam, isMoving ? currentSpeed : 0f);
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = movementInput.normalized * currentSpeed;
    }

    // 2. Reads the physical movement values from your Action Map
    private Vector2 GetMovementInput()
    {
        if (moveActionReference != null && moveActionReference.action != null)
        {
            return moveActionReference.action.ReadValue<Vector2>();
        }
        return Vector2.zero;
    }
}
