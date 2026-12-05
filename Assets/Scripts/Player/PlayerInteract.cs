using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    private Exhibit currentExhibit;

    public void Interact(InputAction.CallbackContext context)
    {
        if (!context.started)
        {
            return;
        }
        if (currentExhibit != null && currentExhibit.ExhibitIsBroken)
        {
            currentExhibit.RepairExhibit();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Exhibit exhibit))
        {
            currentExhibit = exhibit;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Exhibit exhibit) && exhibit == currentExhibit)
        {
            currentExhibit = null;
        }
    }



}
