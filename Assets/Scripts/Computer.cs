using UnityEngine;

public class Computer : MonoBehaviour
{
    public void UseComputer()
    {

        Debug.Log("Computer Used");
        TasksDisplaying taskManager = FindFirstObjectByType<TasksDisplaying>();

        if (taskManager != null)
        {
            taskManager.FindBrokenExhibits();
        }
        else
        {
            Debug.LogWarning("No tasks found");
        }
    }
}
