using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    private Exhibit currentExhibit;
    private bool isHoldingInteract;

    private void Update()
    {
        if(isHoldingInteract && currentExhibit != null && currentExhibit.ExhibitIsBroken)
        {
            currentExhibit.MakeRepair(Time.deltaTime);
        }
    }

    public void Interact(InputAction.CallbackContext context)
    {
        if (!context.started)
        {
            isHoldingInteract = true;

            if (currentExhibit != null && currentExhibit.ExhibitIsBroken)
            {
                currentExhibit.MakeRepair(0f);
            }
        }
        else if (context.canceled)
        {
            isHoldingInteract = false;

            if (currentExhibit != null)
            {
                currentExhibit.ResetRepairProgress();
            }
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
