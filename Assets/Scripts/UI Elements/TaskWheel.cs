using UnityEngine;
using UnityEngine.UI;

public class TaskWheel : MonoBehaviour
{

    public Image circle;
    private float fillTime;
    private float currentTime = 0f;
    private bool isFilling = false;

    void Start()
    {
        circle.fillAmount = 0f;
        circle.enabled = false;

    }

    void Update()
    {
        if (!isFilling) return;
        currentTime += Time.deltaTime;

        circle.fillAmount = Mathf.Clamp01(currentTime / fillTime);

        if (currentTime >= fillTime)
        {
            CompleteTask();
        }

    }
    public void StartTask(float duration)
    {
        fillTime = Mathf.Max(duration, 0.01f);
        currentTime=0f;
        circle.fillAmount = 0f;
        circle.enabled=true;
        isFilling = true;
    }

    public void CancelTask()
    {
        currentTime = 0f;
        circle.fillAmount = 0f;
        circle.enabled = false;
        isFilling = false;
    }

    private void CompleteTask()
    {
        CancelTask();

    }










}
