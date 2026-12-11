using UnityEngine;
using System.Collections;
using Valve.VR.InteractionSystem; // adjust namespace if you're using a different interaction framework

public class Wrench : MonoBehaviour
{
    [Header("Triggering Object")]
    [SerializeField] private GameObject object1;

    [Header("Object To Activate")]
    [SerializeField] private GameObject objectA;

    [Header("Animator")]
    [SerializeField] private Animator targetAnimator;
    [SerializeField] private string triggerName = "Play";

    [Header("Optional Object To Hide")]
    [SerializeField] private GameObject object1ToHide;

    [Header("UI Toggle (After Player Teleport)")]
    [SerializeField] private GameObject uiToDisable;
    [SerializeField] private GameObject uiToEnable;

    [Header("Player Teleport")]
    [SerializeField] private Transform playerToTeleport;
    [SerializeField] private Transform playerTeleportPoint;
    [SerializeField] private float teleportDelay = 5f;

    [Header("GameObject Teleport")]
    [SerializeField] private Transform objectToTeleport;
    [SerializeField] private Transform objectTeleportPoint;

    [Header("Fade (CanvasGroup)")]
    [SerializeField] private CanvasGroup fadeCanvasGroup;
    [SerializeField] private float fadeDuration = 1f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip soundEffect;

    [Header("Toggle Pair After Delay")]
    [SerializeField] private GameObject objectToEnableAfterDelay;
    [SerializeField] private GameObject objectToDisableAfterDelay;
    [SerializeField] private float toggleDelay = 2f;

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
        if (hasTriggered)
            return;

        GameObject hitObject = other.gameObject;

        if (IsSameObjectOrChild(hitObject, object1))
        {
            hasTriggered = true;

            // Release the object from the hand BEFORE hiding/deactivating it
            ReleaseFromHand(hitObject);

            // Play sound
            if (audioSource != null && soundEffect != null)
            {
                audioSource.PlayOneShot(soundEffect);
            }

            // Activate ObjectA
            if (objectA != null)
            {
                objectA.SetActive(true);
            }

            // Play animation
            if (targetAnimator != null && !string.IsNullOrEmpty(triggerName))
            {
                targetAnimator.SetTrigger(triggerName);
            }

            // Teleport object immediately
            if (objectToTeleport != null && objectTeleportPoint != null)
            {
                objectToTeleport.position = objectTeleportPoint.position;
                objectToTeleport.rotation = objectTeleportPoint.rotation;
            }

            // Hide object
            if (object1ToHide != null)
            {
                object1ToHide.SetActive(false);
            }

            // Start delayed object toggle
            StartCoroutine(TogglePairAfterDelay());

            // Start delayed player teleport
            StartCoroutine(TeleportWithFade());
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

    private IEnumerator TogglePairAfterDelay()
    {
        yield return new WaitForSeconds(toggleDelay);

        if (objectToEnableAfterDelay != null)
        {
            objectToEnableAfterDelay.SetActive(true);
        }

        if (objectToDisableAfterDelay != null)
        {
            objectToDisableAfterDelay.SetActive(false);
        }
    }

    private IEnumerator TeleportWithFade()
    {
        float waitBeforeFade = teleportDelay - fadeDuration;

        if (waitBeforeFade > 0f)
        {
            yield return new WaitForSeconds(waitBeforeFade);
        }

        // Fade to black
        yield return StartCoroutine(FadeCanvas(0f, 1f));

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

        // Small pause while screen is black
        yield return new WaitForSeconds(0.2f);

        // Fade back in
        yield return StartCoroutine(FadeCanvas(1f, 0f));

        // Toggle UI AFTER the teleport and fade
        if (uiToDisable != null)
        {
            uiToDisable.SetActive(false);
        }

        if (uiToEnable != null)
        {
            uiToEnable.SetActive(true);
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