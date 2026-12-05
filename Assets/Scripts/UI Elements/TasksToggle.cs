using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class TaskListToggle : MonoBehaviour
{
    [SerializeField] private RectTransform taskPanel;
    private float duration = 0.5f;
    private bool isHidden = false;
    private Vector2 visiblePosition;
    private Vector2 hiddenPosition;
    private Coroutine animationCoroutine;

    void Start()
    {
        visiblePosition = taskPanel.anchoredPosition;
        hiddenPosition = visiblePosition + new Vector2(taskPanel.rect.width + 100f, 0);
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.tabKey.wasPressedThisFrame)
        {
            ToggleTasklist();
        }
    }

    public void ToggleTasklist()
    {
        isHidden = !isHidden;

        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
        }
        Vector2 target = isHidden ? hiddenPosition : visiblePosition;
        animationCoroutine = StartCoroutine(Slide(target));
    }
    private IEnumerator Slide(Vector2 target)
    {
        Vector2 start = taskPanel.anchoredPosition;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime; //dziala nawet gdy gra jest zapauzowana.

            float i = Mathf.Clamp01(elapsed / duration); //przedzial 0-1
            i = Mathf.SmoothStep(0f, 1f, i);

            taskPanel.anchoredPosition = Vector2.Lerp(start, target, i);

            yield return null;
        }

        taskPanel.anchoredPosition = target;
        animationCoroutine = null;
    }
}