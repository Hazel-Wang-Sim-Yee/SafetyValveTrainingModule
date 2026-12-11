/* Author: Chong Yu Xiang  
 * Filename: ScreenTransition
 * Descriptions: Fade in and out of loading screen when changing scenes
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SceneTransition : MonoBehaviour
{
    private CanvasGroup fadeCanvas;

    private void Awake()
    {
        // Find canvas to fade
        fadeCanvas = GetComponent<CanvasGroup>();
        fadeCanvas.alpha = 0;
    }

    // Call to fade out loading screen
    public IEnumerator FadeOutCoroutine(float duration)
    {
        float elapsedTime = 0;

        while (elapsedTime < duration) // Loop for duration
        {
            fadeCanvas.alpha = Mathf.Lerp(1, 0, elapsedTime / duration); // Increment fade out canvas
            elapsedTime += Time.deltaTime; // Increment time
            yield return null; // Go to next frame
        }
        fadeCanvas.alpha = 0; // Make sure canvas is transparent
    }

    // Call to fade in loading screen
    public IEnumerator FadeInCoroutine(float duration)
    {
        float elapsedTime = 0;

        while (elapsedTime < duration) // Loop for duration
        {
            fadeCanvas.alpha = Mathf.Lerp(0, 1, elapsedTime / duration); // Increment fade in canvas
            elapsedTime += Time.deltaTime; // Increment time
            yield return null;// Go to next frame
        }
        fadeCanvas.alpha = 1; // Make sure canvas is opaque
    }
}
