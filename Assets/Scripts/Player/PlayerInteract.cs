using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteract : MonoBehaviour
{
    private Computer currentComputer;
    private Exhibit currentExhibit;
    private bool isHoldingInteract;

    private TaskWheel taskWheel;

    private void Update()
    {
        if (isHoldingInteract && currentExhibit != null
            && currentExhibit.ExhibitIsBroken)
        {
            currentExhibit.MakeRepair(Time.deltaTime);

            if (!currentExhibit.ExhibitIsBroken)
            {
                isHoldingInteract = false;
                taskWheel?.CancelTask();
            }
            else
            {
                taskWheel?.UpdateProgress(currentExhibit.RepairProgress);
            }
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

            if (currentExhibit != null && currentExhibit.ExhibitIsBroken)
            {
                if (taskWheel == null)
                {
                    taskWheel = FindFirstObjectByType<TaskWheel>();
                }

                isHoldingInteract = true;

                taskWheel?.StartTask();
            }
        }
        else if (context.canceled)
        {
            isHoldingInteract = false;

            if (currentExhibit != null)
            {
                currentExhibit.ResetRepairProgress();
            }

            taskWheel?.CancelTask();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Exhibit exhibit))
        {
            if (currentExhibit != null && currentExhibit != exhibit)
            {
                currentExhibit.ResetRepairProgress();
                isHoldingInteract = false;
                taskWheel?.CancelTask();
            }

            currentExhibit = exhibit;
        }
        else if (collision.TryGetComponent(out Computer computer))
        {
            currentComputer = computer;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Exhibit exhibit)
            && exhibit == currentExhibit)
        {
            currentExhibit.ResetRepairProgress();

            isHoldingInteract = false;
            taskWheel?.CancelTask();

            currentExhibit = null;
        }
        else if (collision.TryGetComponent(out Computer computer)
                 && computer == currentComputer)
        {
            currentComputer = null;
        }
    }
}