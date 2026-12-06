using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class TasksDisplaying : MonoBehaviour
{
    [SerializeField] private TMP_Text tasksDisplay;

    private readonly List<Exhibit> allExhibits = new List<Exhibit>();
    private readonly List<Exhibit> activeTasks = new List<Exhibit>();

    private void OnEnable()
    {
        Exhibit.OnExhibitRepaired += HandleExhibitRepaired;
    }

    private void OnDisable()
    {
        Exhibit.OnExhibitRepaired -= HandleExhibitRepaired;
    }


    public void FindBrokenExhibits()
    {
        Exhibit[] allExhibits  = FindObjectsByType<Exhibit>(FindObjectsSortMode.None);
        Debug.Log($"{allExhibits.Length}");
        bool isAdded = false;

        foreach (Exhibit exhibit in allExhibits)
        {
            if (exhibit.ExhibitIsBroken && !activeTasks.Contains(exhibit))
            {
                activeTasks.Add(exhibit);
                isAdded = true;
            }
        }

        if (isAdded)
        {
            UpdateTaskList();
        }
    }



    private void HandleExhibitRepaired(Exhibit exhibit)
    {
        if (activeTasks.Remove(exhibit))
        {
            UpdateTaskList();
        }
    }

    private void UpdateTaskList()
    {
        if (activeTasks.Count == 0)
        {
            return;
        }
        tasksDisplay.text = "";

        foreach (Exhibit exhibit in activeTasks)
        {
            tasksDisplay.text += "- " + exhibit.TaskLabel + "\n";
        }


    }
 
}
