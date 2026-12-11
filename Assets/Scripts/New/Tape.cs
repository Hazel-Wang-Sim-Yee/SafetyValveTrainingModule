using UnityEngine;
using System.Collections;

public class Tape : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip soundEffect;

    [Header("GameObject Switch After 8 Seconds")]
    [SerializeField] private GameObject objectToDisable;
    [SerializeField] private GameObject objectToEnable;
    [SerializeField] private float switchDelay = 8f;

    [Header("After Additional 3 Seconds")]
    [SerializeField] private float extraDelay = 3f;

    [Header("UI Toggle")]
    [SerializeField] private GameObject uiToDisable;
    [SerializeField] private GameObject uiToEnable;

    [Header("Objects After Extra Delay")]
    [SerializeField] private GameObject objectToDisableAfterExtra;
    [SerializeField] private GameObject objectToEnableAfterExtra;

    [Header("Player Teleport")]
    [SerializeField] private Transform playerToTeleport;
    [SerializeField] private Transform playerTeleportPoint;

    [Header("Fade Transition")]
    [SerializeField] private CanvasGroup fadeCanvasGroup;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float blackScreenHoldTime = 0.15f;

    private void OnEnable()
    {
        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.alpha = 0f;
            fadeCanvasGroup.gameObject.SetActive(true);
        }

        if (audioSource != null && soundEffect != null)
        {
            audioSource.PlayOneShot(soundEffect);
        }

        StartCoroutine(TapeSequence());
    }

    private IEnumerator TapeSequence()
    {
        // Wait 8 seconds → switch objects
        yield return new WaitForSeconds(switchDelay);

        if (objectToDisable != null)
            objectToDisable.SetActive(false);

        if (objectToEnable != null)
            objectToEnable.SetActive(true);

        // Wait additional 3 seconds (with fade timing)
        float waitBeforeFade = extraDelay - fadeDuration;

        if (waitBeforeFade > 0f)
            yield return new WaitForSeconds(waitBeforeFade);

        // UI toggle
        if (uiToDisable != null)
            uiToDisable.SetActive(false);

        if (uiToEnable != null)
            uiToEnable.SetActive(true);

        // Disable another object
        if (objectToDisableAfterExtra != null)
            objectToDisableAfterExtra.SetActive(false);

        // Enable another object
        if (objectToEnableAfterExtra != null)
        {
            objectToEnableAfterExtra.SetActive(true);
            Debug.Log("Enabled object after extra delay");
        }

        // Fade to black
        if (fadeCanvasGroup != null)
            yield return StartCoroutine(FadeCanvas(0f, 1f));

        // Teleport player
        if (playerToTeleport != null && playerTeleportPoint != null)
        {
            CharacterController cc = playerToTeleport.GetComponent<CharacterController>();

            if (cc != null) cc.enabled = false;

            playerToTeleport.position = playerTeleportPoint.position;
            playerToTeleport.rotation = playerTeleportPoint.rotation;

            if (cc != null) cc.enabled = true;
        }

        // Hold briefly
        yield return new WaitForSeconds(blackScreenHoldTime);

        // Fade back in
        if (fadeCanvasGroup != null)
            yield return StartCoroutine(FadeCanvas(1f, 0f));
    }

    private IEnumerator FadeCanvas(float startAlpha, float endAlpha)
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);
            fadeCanvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, t);
            yield return null;
        }

        fadeCanvasGroup.alpha = endAlpha;
    }
}