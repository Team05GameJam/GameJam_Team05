using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 10f;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private bool canControlPlayer = true;
    
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (canControlPlayer)
        {
            rb.linearVelocity = moveInput * movementSpeed;
        }
        UpdateFacingDirection();
    }

    public void Move(InputAction.CallbackContext context) {
        {
            moveInput = context.ReadValue<Vector2>();
        } 
    }

    public void DisableControl()
    {
        canControlPlayer = false;
        rb.linearVelocity = Vector2.zero;
    }

    public void EnableControl()
    {
        canControlPlayer = true;
    }
    
    private void UpdateFacingDirection()
    {
        if (moveInput.sqrMagnitude < 0.01f)
        {
            return;
        }

        if (Mathf.Abs(moveInput.x) > Mathf.Abs(moveInput.y))
        {
            transform.up = moveInput.x > 0 ? Vector2.right : Vector2.left;
        }
        else if (Mathf.Abs(moveInput.y) > Mathf.Abs(moveInput.x))
        {
            transform.up = moveInput.y > 0 ? Vector2.up : Vector2.down;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, transform.up * 1.5f);
    }
}
