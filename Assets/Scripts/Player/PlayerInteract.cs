using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    private Computer currentComputer;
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
        if (context.started)
        {

            if (currentComputer != null)
            {
                currentComputer.UseComputer();
                return;
            }

            isHoldingInteract = true;

            if (currentExhibit != null && currentExhibit.ExhibitIsBroken)
            {
                currentExhibit.MakeRepair(0f);
            }
        }
        else if (context.canceled)
        {
            StopRepairing();
        }
     
    }

    private void StopRepairing()
    {
        isHoldingInteract = false;
        if (currentExhibit != null)
            currentExhibit.ResetRepairProgress();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Exhibit exhibit))
        {
            currentExhibit = exhibit;
        }

        else if (collision.TryGetComponent(out Computer computer))
        {
            currentComputer = computer;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Exhibit exhibit) && exhibit == currentExhibit)
        {
            currentExhibit = null;
        }
        else if (collision.TryGetComponent(out Computer computer) && computer == currentComputer)
        {
            currentComputer = null;
        }
    }



}
