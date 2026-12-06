using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    private Exhibit currentExhibit;
    private bool isHoldingInteract;
    private TaskWheel taskWheel;

    private void Update()
    {
        if(isHoldingInteract && currentExhibit != null && currentExhibit.ExhibitIsBroken)
        {
            currentExhibit.MakeRepair(Time.deltaTime);
        }
    }

    public void Interact(InputAction.CallbackContext context)
    {
        if (taskWheel == null)
            taskWheel = FindFirstObjectByType<TaskWheel>();

        if (taskWheel == null) return;

        if (context.started)
        {
            isHoldingInteract = true;

            if (currentExhibit != null && currentExhibit.ExhibitIsBroken)
            {
                currentExhibit.MakeRepair(0f);
                taskWheel.StartTask(currentExhibit.RepairDuration);

            }
        }
        else if (context.canceled)
        {
            isHoldingInteract = false;

            if (currentExhibit != null)
            {
                currentExhibit.ResetRepairProgress();
            }
            taskWheel.CancelTask();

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
            currentExhibit.ResetRepairProgress();
            taskWheel?.CancelTask();

            isHoldingInteract = false;
            currentExhibit = null;
        }
    }



}
