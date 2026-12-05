using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private Transform target;
    [SerializeField] private Vector2 offset;

    void FixedUpdate()
    {
        Vector3 newPosition = new Vector3(target.position.x + offset.x, target.position.y + offset.y, -10f);
        transform.position = Vector3.Slerp(transform.position, newPosition, Time.deltaTime * speed);
    }
}