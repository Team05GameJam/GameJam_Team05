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
}
