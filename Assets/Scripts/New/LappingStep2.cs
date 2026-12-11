using System.Collections;
using UnityEngine;
using Valve.VR.InteractionSystem; // adjust namespace if you're using a different interaction framework

public class OrderedTriggerStep2 : MonoBehaviour
{
    [Header("Triggering Object")]
    [SerializeField] private GameObject object2;

    [Header("Object To Activate")]
    [SerializeField] private GameObject objectB;

    [Header("Optional Object To Hide")]
    [SerializeField] private GameObject object2ToHide;

    [Header("Animator Settings")]
    [SerializeField] private Animator targetAnimator;
    [SerializeField] private string triggerName = "Play";

    [Header("Audio Settings")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip startSound;

    [Header("Teleport Settings")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform playerTeleportPoint;
    [SerializeField] private Transform objectToTeleport;
    [SerializeField] private Transform objectTeleportPoint;

    [Header("UI Settings")]
    [SerializeField] private GameObject uiToDisable;
    [SerializeField] private GameObject uiToEnable;

    [Header("Transition Settings")]
    [SerializeField] private CanvasGroup fadeCanvasGroup;
    [SerializeField] private float totalDelayBeforeTeleport = 7f;
    [SerializeField] private float fadeDuration = 1f;

    private bool hasTriggered = false;
    private Collider triggerCol;

    private void Awake()
    {
        triggerCol = GetComponent<Collider>();

        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.alpha = 0f;
            fadeCanvasGroup.blocksRaycasts = false;
            fadeCanvasGroup.interactable = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;

        GameObject hitObject = other.gameObject;

        if (!IsSameObjectOrChild(hitObject, object2))
            return;

        hasTriggered = true;

        // Release the object from the hand BEFORE hiding/deactivating it
        ReleaseFromHand(hitObject);

        if (objectB != null)
        {
            objectB.SetActive(true);
            Debug.Log("Step 2: Object2 triggered ObjectB");
        }

        if (object2ToHide != null)
        {
            object2ToHide.SetActive(false);
        }

        if (targetAnimator != null && !string.IsNullOrEmpty(triggerName))
        {
            targetAnimator.SetTrigger(triggerName);
            Debug.Log("Step 2: Animator trigger activated");
        }

        if (audioSource != null && startSound != null)
        {
            audioSource.PlayOneShot(startSound);
        }

        if (triggerCol != null)
        {
            triggerCol.enabled = false;
        }

        StartCoroutine(AnimationSequenceCoroutine());
    }

    private void ReleaseFromHand(GameObject obj)
    {
        Interactable interactable = obj.GetComponentInParent<Interactable>();
        if (interactable != null && interactable.attachedToHand != null)
        {
            Hand holdingHand = interactable.attachedToHand;
            holdingHand.DetachObject(interactable.gameObject);
            Debug.Log("Step 2: Released object from hand before deactivating");
        }
    }

    private IEnumerator AnimationSequenceCoroutine()
    {
        float waitBeforeFade = totalDelayBeforeTeleport - fadeDuration;

        if (waitBeforeFade > 0f)
            yield return new WaitForSeconds(waitBeforeFade);

        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.blocksRaycasts = true;
            yield return StartCoroutine(FadeCanvas(0f, 1f, fadeDuration));
        }
        else
        {
            yield return new WaitForSeconds(fadeDuration);
        }

        // Teleport (camera alignment handled by another script)
        if (player != null && playerTeleportPoint != null)
        {
            CharacterController cc = player.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            player.position = playerTeleportPoint.position;
            player.rotation = playerTeleportPoint.rotation;

            if (cc != null) cc.enabled = true;
        }

        if (objectToTeleport != null && objectTeleportPoint != null)
        {
            objectToTeleport.position = objectTeleportPoint.position;
            objectToTeleport.rotation = objectTeleportPoint.rotation;

            Rigidbody rb = objectToTeleport.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.velocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }

        if (uiToDisable != null)
            uiToDisable.SetActive(false);

        if (uiToEnable != null)
            uiToEnable.SetActive(true);

        if (fadeCanvasGroup != null)
        {
            yield return new WaitForSeconds(0.1f);
            yield return StartCoroutine(FadeCanvas(1f, 0f, fadeDuration));
            fadeCanvasGroup.blocksRaycasts = false;
        }
    }

    private IEnumerator FadeCanvas(float startAlpha, float endAlpha, float duration)
    {
        float time = 0f;
        fadeCanvasGroup.alpha = startAlpha;

        while (time < duration)
        {
            time += Time.deltaTime;
            fadeCanvasGroup.alpha = Mathf.Lerp(startAlpha, endAlpha, time / duration);
            yield return null;
        }

        fadeCanvasGroup.alpha = endAlpha;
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