using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float movementSpeed = 10f;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private bool canControlPlayer = true;
    private Animator _animator;
    public Vector2 Orientation = new Vector2(0,-1);

    private AudioSource _audioSource;
    [SerializeField] private AudioClip _footstepsSound;
    private float footstepDelay = 0.6f;
    private float _currentFootstepTimer;
    
    private void Start()
    {
        _currentFootstepTimer = footstepDelay;
        rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (canControlPlayer)
        {
            rb.linearVelocity = moveInput * movementSpeed;
        }

        if (rb.linearVelocity.magnitude > 0.1f)
        {
            if (_currentFootstepTimer < 0f)
            {
                PlayFootstepSound();
                _currentFootstepTimer = footstepDelay;
            }
            else
            {
                _currentFootstepTimer -= Time.deltaTime;
            }
        }
        UpdateFacingDirection();
    }

    public void Move(InputAction.CallbackContext context)
    {
        
        
        _animator.SetBool("isWalking", true);
        
        if(context.canceled)
        {
            _animator.SetBool("isWalking", false);
            _animator.SetFloat("LastInputX",moveInput.x );
            _animator.SetFloat("LastInputY",moveInput.y );
            
        }
        moveInput = context.ReadValue<Vector2>();
        if(Mathf.Abs(moveInput.x) > 0) Orientation = new Vector2(moveInput.x > 0 ? 1 : -1, 0);
        else if(Mathf.Abs(moveInput.y) > 0) Orientation = new Vector2(0, moveInput.normalized.y);
        _animator.SetFloat("InputX", moveInput.x);
        _animator.SetFloat("InputY", moveInput.y);
        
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

    public void PlayFootstepSound()
    {
        _audioSource.pitch = Random.Range(0.8f, 1.2f);
        _audioSource.PlayOneShot(_footstepsSound);
    }
    
    private void UpdateFacingDirection()
    {
        if (moveInput.sqrMagnitude < 0.01f)
        {
            return;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, transform.up * 1.5f);
    }
}
