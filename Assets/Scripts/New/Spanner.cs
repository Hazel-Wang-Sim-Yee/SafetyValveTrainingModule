using UnityEngine;
using System.Collections;
using Valve.VR.InteractionSystem; // adjust namespace if you're using a different interaction framework

public class Spanner : MonoBehaviour
{
    [Header("Triggering Object")]
    [SerializeField] private GameObject object1;
    [Header("Animator")]
    [SerializeField] private Animator targetAnimator;
    [SerializeField] private string triggerName = "Play";
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip soundEffect;
    [Header("UI Toggle (Delayed)")]
    [SerializeField] private GameObject uiToDisable;
    [SerializeField] private GameObject uiToEnable;
    [Header("Objects After Delay")]
    [SerializeField] private GameObject objectToActivateAfterDelay;
    [SerializeField] private GameObject objectToDisableAfterDelay;
    [SerializeField] private float delay = 5f;
    [Header("Optional Object To Hide Immediately")]
    [SerializeField] private GameObject object1ToHide;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;
        GameObject hitObject = other.gameObject;

        if (IsSameObjectOrChild(hitObject, object1))
        {
            hasTriggered = true;

            // Release the object from the hand BEFORE hiding/deactivating it
            ReleaseFromHand(hitObject);

            //  Play sound immediately
            if (audioSource != null && soundEffect != null)
            {
                audioSource.PlayOneShot(soundEffect);
                Debug.Log("Spanner sound played");
            }
            // Play animation immediately
            if (targetAnimator != null && !string.IsNullOrEmpty(triggerName))
            {
                targetAnimator.SetTrigger(triggerName);
                Debug.Log("Spanner animation triggered");
            }
            // Hide object1 immediately (optional)
            if (object1ToHide != null)
            {
                object1ToHide.SetActive(false);
            }
            // Start delayed actions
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
        yield return new WaitForSeconds(delay);
        // UI toggle
        if (uiToDisable != null)
            uiToDisable.SetActive(false);
        if (uiToEnable != null)
            uiToEnable.SetActive(true);
        // Activate object
        if (objectToActivateAfterDelay != null)
        {
            objectToActivateAfterDelay.SetActive(true);
            Debug.Log("Activated object after delay");
        }
        // Disable object
        if (objectToDisableAfterDelay != null)
        {
            objectToDisableAfterDelay.SetActive(false);
            Debug.Log("Disabled object after delay");
        }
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