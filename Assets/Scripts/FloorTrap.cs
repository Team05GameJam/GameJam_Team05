using UnityEngine;

public class FloorTrap : MonoBehaviour
{
    [SerializeField] private int hoursToAdd;
    [SerializeField] private int minutesToAdd;

    private float timeToEnable = 2;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            //zegar.AddHours(hoursToAdd);
            //zegar.AddMinutes(hoursToAdd);
            
            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<Collider2D>().enabled = false;
            
            FindAnyObjectByType<PlayerMovement>().DisableControl();
            Invoke("EnableControl", timeToEnable);
        }
    }

    void EnableControl()
    {
        FindAnyObjectByType<PlayerMovement>().EnableControl();
    }
}
