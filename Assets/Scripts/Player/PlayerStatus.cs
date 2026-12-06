using System;
using UnityEngine;

public class PlayerStatus : MonoBehaviour
{
    private PlayerMovement _playerMovement;
    private Rigidbody2D _playerBody;
    private Flashlight _flashlight;
    private void Awake()
    {
        _playerMovement = GetComponent<PlayerMovement>();
        _playerBody = GetComponent<Rigidbody2D>();
        _flashlight = GetComponent<Flashlight>();
    }

    public Vector2 GetPlayerOrientationVector()
    {
        return new Vector2(_playerMovement.transform.up.x, _playerMovement.transform.up.y);
    }
    
    public Vector2 GetPlayerPosition()
    {
        return new Vector2(_playerMovement.transform.position.x, _playerMovement.transform.position.y);
    }
    [Header("LayerMasks")]
    [SerializeField] private LayerMask enemyLayerMask;
    [SerializeField] private LayerMask obstacleLayerMask;

    [Header("IsEnemyInSight")]
    [SerializeField] private float viewRadius;
    [SerializeField] private float viewAngle;
    public bool IsEnemyInSight()
    {
        Vector2 pos = transform.position;
        var hits = Physics2D.OverlapCircleAll(pos, viewRadius, enemyLayerMask);

        foreach (var hit in hits)
        { 
            
            Vector2 direction = ((Vector2)hit.transform.position - pos).normalized;

            if (Vector2.Angle(_playerMovement.Orientation, direction) > viewAngle * 0.5f) continue;
            float castDistance = Vector2.Distance(pos, hit.transform.position);
            if (!Physics2D.Raycast(pos, direction, castDistance, obstacleLayerMask))
            {
                return true;
            }
        }
        
        return false;
    }
    
    [Header("IsObstacleBlocking")]
    [SerializeField] private float castDistance = 50;
    

    public bool IsObstacleBlocking(Vector2 target)
    {
        if (Physics2D.Raycast(transform.position, target, castDistance, obstacleLayerMask))
        {
            return true;
        }
        return false;
    }

    public bool IsFlashlightOn()
    {
        return _flashlight.IsFlashlightOn();
    }

    public bool IsPlayerMoving()
    {
        return !Mathf.Approximately(_playerBody.linearVelocityX, 0) || !Mathf.Approximately(_playerBody.linearVelocityY, 0);
    }

    public enum Area
    {
        Medieval, Antique, Dino, Japan
    }

    public Area GetCurrentPlayerArea()
    {
        return Area.Medieval;
    }

    public void OnDrawGizmos()
    {

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, viewRadius);
        if (_playerMovement)
        {
            Vector3 left  = Quaternion.Euler(0, 0,  viewAngle * 0.5f) * _playerMovement.Orientation;
            Vector3 right = Quaternion.Euler(0, 0, -viewAngle * 0.5f) * _playerMovement.Orientation;
            
            Gizmos.color = Color.magenta;
            Gizmos.DrawLine(transform.position, transform.position + left  * viewRadius);
            Gizmos.DrawLine(transform.position, transform.position + right * viewRadius);
        }
        
    }
}
