using System.Collections;
using UnityEngine;

public class Computer : MonoBehaviour
{
    [SerializeField] private Sprite computerOff;
    [SerializeField] private Sprite computerOn;
    [SerializeField] private float onFor = 0f;

    private SpriteRenderer sr;
    private Coroutine resetCoroutine;

    private void Awake()
    {
        sr = GetComponentInChildren<SpriteRenderer>();

        if (sr != null && computerOff == null)
        {
            computerOff = sr.sprite;
        }
    }


    public void UseComputer()
    {
        SetActiveSprite(true);

        if (onFor > 0f)
        {
            if (resetCoroutine != null)
            {
                StopCoroutine(resetCoroutine);
            }
            resetCoroutine = StartCoroutine(ResetAfterTime());

        }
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


    private IEnumerator ResetAfterTime()
    {
        yield return new WaitForSeconds(onFor);
        SetActiveSprite(false);
        resetCoroutine = null;
    }

    private void SetActiveSprite(bool isActive)
    {
        if (sr == null)
        {
            return;
        }

        if (isActive && computerOn != null)
        {
            sr.sprite = computerOn;
        }
        else if (!isActive && computerOff != null)
        {
            sr.sprite = computerOff;
        }


    }


}
