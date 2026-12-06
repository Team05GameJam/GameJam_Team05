using UnityEngine;
using UnityEngine.UI;

public class TaskWheel : MonoBehaviour
{
    public Image circle;

    void Awake()
    {
        CancelTask();
    }

    public void StartTask()
    {
        circle.fillAmount = 0f;
        circle.enabled = true;
    }

    public void UpdateProgress(float progress)
    {
        circle.fillAmount = Mathf.Clamp01(progress);
    }

    public void CancelTask()
    {
        circle.fillAmount = 0f;
        circle.enabled = false;
    }
}