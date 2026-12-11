using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPopupFade : MonoBehaviour
{
    private CanvasGroup fadeCanvas;

    private void Awake()
    {
        // Find canvas to fade
        fadeCanvas = GetComponent<CanvasGroup>();
        fadeCanvas.alpha = 0;
    }

    public void callFadeOut(float duration)
    {
        StopAllCoroutines();
        StartCoroutine(FadeOutCoroutine(duration));
    }

    public void callFadeIn(float duration)
    {
        StopAllCoroutines();
        StartCoroutine(FadeInCoroutine(duration));
    }

    // Call to fade out loading screen
    public IEnumerator FadeOutCoroutine(float duration)
    {
        float elapsedTime = 0;
        float startingAlpha = fadeCanvas.alpha;

        while (elapsedTime < duration) // Loop for duration
        {
            fadeCanvas.alpha = Mathf.Lerp(startingAlpha, 0, elapsedTime / duration); // Increment fade out canvas
            elapsedTime += Time.deltaTime; // Increment time
            yield return null; // Go to next frame
        }
        fadeCanvas.alpha = 0; // Make sure canvas is transparent
    }

    // Call to fade in loading screen
    public IEnumerator FadeInCoroutine(float duration)
    {
        Debug.Log("Fading in canvas");
        float elapsedTime = 0;
        float startingAlpha = fadeCanvas.alpha;

        while (elapsedTime < duration) // Loop for duration
        {
            fadeCanvas.alpha = Mathf.Lerp(startingAlpha, 1, elapsedTime / duration); // Increment fade in canvas
            elapsedTime += Time.deltaTime; // Increment time
            yield return null;// Go to next frame
        }
        fadeCanvas.alpha = 1; // Make sure canvas is opaque

        yield return new WaitForSeconds(2f);

        if (fadeCanvas.alpha == 1)
        {
            StartCoroutine(FadeOutCoroutine(1));
        }
    }
}
