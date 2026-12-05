using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class TasksDisplaying : MonoBehaviour
{
    [SerializeField] private TMP_Text tasksDisplay;

    private string[] rooms = {"Red","Green","Blue"};


    private string[] tasks =
    {
        "Remantle the Armour on the stand",
        "Rebuild the Dinosour skeleton",
        "Repair the Vase",
        "",

    };

    private List<Vector2Int> activeTasks = new List<Vector2Int>();



    void Start()
    {
        NewTask(1);
    }

    public void NewTask(int amount)
    {
        List<Vector2Int> availableTasks = new List<Vector2Int>();
        for (int i = 0; i < rooms.Length; i++)
        {
            for (int j = 0; j < tasks.Length; j++)
            {
                if (string.IsNullOrWhiteSpace(tasks[j]))
                    continue;
                Vector2Int task = new Vector2Int(i, j);

                if (!activeTasks.Contains(task))
                {
                    availableTasks.Add(task);
                }
            }
        }
        for (int i = 0; i < amount; i++)
        {
            if (availableTasks.Count == 0)
                break;

            int random = Random.Range(0, availableTasks.Count);

            activeTasks.Add(availableTasks[random]);
            availableTasks.RemoveAt(random);
        }

        UpdateTaskList();
            
    }

    public void RemoveTask(int room, int task)
    {
        activeTasks.Remove(new Vector2Int(room, task));
        UpdateTaskList();
    }

    private void UpdateTaskList()
    {
        tasksDisplay.text = "";

        foreach (Vector2Int task in activeTasks)
        {
            tasksDisplay.text += "• " + tasks[task.y]
                + " in " + rooms[task.x] + "\n";
        }
    }



 
}
