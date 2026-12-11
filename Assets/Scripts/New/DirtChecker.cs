using System.Collections;
using UnityEngine;

public class InactiveObjectTrigger : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private GameObject targetObject;

    [Header("Object To Disable After Cleaning")]
    [SerializeField] private GameObject objectToDisableAfterCleaning;
    [SerializeField] private GameObject faceShieldUI;

    [Header("Timing")]
    [SerializeField] private float totalDelay = 5f;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float blackScreenHoldTime = 0.1f;

    [Header("Transition")]
    [SerializeField] private UIFadeTransition fadeTransition;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip triggerSound;

    [Header("Teleport")]
    [SerializeField] private Transform playerRoot;
    [SerializeField] private Transform teleportPoint;

    [Header("UI Toggle")]
    [SerializeField] private GameObject uiToEnable;
    [SerializeField] private GameObject uiToDisable;

    private bool triggered = false;

    private void Update()
    {
        if (triggered || targetObject == null) return;

        if (!targetObject.activeInHierarchy)
        {
            triggered = true;
            StartCoroutine(HandleTrigger());
        }
    }

    private IEnumerator HandleTrigger()
    {
        // Play sound
        if (triggerSound != null)
        {
            if (audioSource != null)
                audioSource.PlayOneShot(triggerSound);
            else
                AudioSource.PlayClipAtPoint(triggerSound, transform.position);
        }

        float waitBeforeFade = totalDelay - fadeDuration;
        if (waitBeforeFade > 0f)
            yield return new WaitForSeconds(waitBeforeFade);

        // Fade in
        if (fadeTransition != null)
            yield return StartCoroutine(fadeTransition.FadeIn(fadeDuration));
        else
            yield return new WaitForSeconds(fadeDuration);

        if (blackScreenHoldTime > 0f)
            yield return new WaitForSeconds(blackScreenHoldTime);

        // Teleport (camera alignment handled by another script)
        if (playerRoot != null && teleportPoint != null)
        {
            CharacterController cc = playerRoot.GetComponent<CharacterController>();
            Rigidbody rb = playerRoot.GetComponent<Rigidbody>();

            if (cc != null) cc.enabled = false;
            if (rb != null)
            {
                rb.velocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            playerRoot.position = teleportPoint.position;
            playerRoot.rotation = teleportPoint.rotation;

            if (cc != null) cc.enabled = true;
        }

        // UI toggle
        if (uiToEnable != null)
            uiToEnable.SetActive(true);
        if (uiToDisable != null)
            uiToDisable.SetActive(false);

        // Disable object after cleaning sequence completes
        if (objectToDisableAfterCleaning != null)
        {
            objectToDisableAfterCleaning.SetActive(false);
            if (faceShieldUI != null)
            {
                faceShieldUI.SetActive(false);
            }
            Debug.Log("Disabled object after cleaning sequence");
        }

        // Fade out
        if (fadeTransition != null)
            yield return StartCoroutine(fadeTransition.FadeOut(fadeDuration));
    }
}