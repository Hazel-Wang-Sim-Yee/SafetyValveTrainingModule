using UnityEngine;
using System.Collections;
using Valve.VR.InteractionSystem; // adjust namespace if you're using a different interaction framework

public class Part6_1 : MonoBehaviour
{
    [Header("Triggering Object")]
    [SerializeField] private GameObject object1;

    [Header("Object1 To Hide")]
    [SerializeField] private GameObject object1ToHide;

    [Header("Count Up")]
    [SerializeField] private UICountUpMM countUpScript;

    [Header("Animator")]
    [SerializeField] private Animator targetAnimator;
    [SerializeField] private string triggerName = "Play";

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip soundEffect;

    [Header("Player Teleport")]
    [SerializeField] private Transform playerToTeleport;
    [SerializeField] private Transform playerTeleportPoint;

    [Header("Fade Transition")]
    [SerializeField] private CanvasGroup fadeCanvasGroup;
    [SerializeField] private float fadeDuration = 1f;

    [Header("UI Toggle After Delay")]
    [SerializeField] private GameObject uiToDisable;
    [SerializeField] private GameObject uiToEnable;

    [Header("Object To Disable After Delay")]
    [SerializeField] private GameObject objectToDisableAfterDelay;

    [SerializeField] private float delay = 8f;

    private bool hasTriggered = false;

    private void Start()
    {
        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.alpha = 0f;
            fadeCanvasGroup.gameObject.SetActive(true);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;

        GameObject hitObject = other.gameObject;

        if (IsSameObjectOrChild(hitObject, object1))
        {
            hasTriggered = true;

            // Release the object from the hand BEFORE hiding/deactivating it
            ReleaseFromHand(hitObject);

            if (audioSource != null && soundEffect != null)
            {
                audioSource.PlayOneShot(soundEffect);
            }

            if (object1ToHide != null)
            {
                object1ToHide.SetActive(false);
            }

            if (countUpScript != null)
            {
                countUpScript.StartCountUp();
            }

            if (targetAnimator != null && !string.IsNullOrEmpty(triggerName))
            {
                targetAnimator.SetTrigger(triggerName);
            }

            StartCoroutine(DelayedActions());
        }
    }

    private void ReleaseFromHand(GameObject obj)
    {
        Interactable interactable = obj.GetComponentInParent<Interactable>();
        if (interactable != null && interactable.attachedToHand != null)
        {
            Hand holdingHand = interactable.attachedToHand;
            holdingHand.DetachObject(interactable.gameObject);
            Debug.Log("Released object from hand before deactivating");
        }
    }

    private IEnumerator DelayedActions()
    {
        float waitBeforeFade = delay - fadeDuration;

        if (waitBeforeFade > 0f)
        {
            yield return new WaitForSeconds(waitBeforeFade);
        }

        if (fadeCanvasGroup != null)
        {
            yield return StartCoroutine(FadeCanvas(0f, 1f));
        }

        // Teleport player (camera alignment handled by another script)
        if (playerToTeleport != null && playerTeleportPoint != null)
        {
            CharacterController cc = playerToTeleport.GetComponent<CharacterController>();

            if (cc != null)
                cc.enabled = false;

            playerToTeleport.position = playerTeleportPoint.position;
            playerToTeleport.rotation = playerTeleportPoint.rotation;

            if (cc != null)
                cc.enabled = true;
        }

        if (uiToDisable != null)
        {
            uiToDisable.SetActive(false);
        }

        if (uiToEnable != null)
        {
            uiToEnable.SetActive(true);
        }

        // Disable object after 8 seconds
        if (objectToDisableAfterDelay != null)
        {
            objectToDisableAfterDelay.SetActive(false);
        }

        yield return new WaitForSeconds(0.15f);

        if (fadeCanvasGroup != null)
        {
            yield return StartCoroutine(FadeCanvas(1f, 0f));
        }
    }

    private IEnumerator FadeCanvas(float start, float end)
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);
            fadeCanvasGroup.alpha = Mathf.Lerp(start, end, t);
            yield return null;
        }

        fadeCanvasGroup.alpha = end;
    }

    private bool IsSameObjectOrChild(GameObject enteredObject, GameObject targetObject)
    {
        if (enteredObject == null || targetObject == null)
            return false;

        if (enteredObject == targetObject)
            return true;

        return enteredObject.transform.IsChildOf(targetObject.transform);
    }
}