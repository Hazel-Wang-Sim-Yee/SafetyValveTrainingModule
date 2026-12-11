using System.Collections;
using UnityEngine;

public class UIFadeTransition : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;

    private void Awake()
    {
        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
        {
            Debug.LogError("UIFadeTransition: No CanvasGroup found.");
            enabled = false;
            return;
        }

        canvasGroup.alpha = 0f;
    }

    public IEnumerator FadeIn(float duration)
    {
        float time = 0f;
        canvasGroup.alpha = 0f;

        while (time < duration)
        {
            time += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, time / duration);
            yield return null;
        }

        canvasGroup.alpha = 1f;
    }

    public IEnumerator FadeOut(float duration)
    {
        float time = 0f;
        canvasGroup.alpha = 1f;

        while (time < duration)
        {
            time += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, time / duration);
            yield return null;
        }

        canvasGroup.alpha = 0f;
    }
}