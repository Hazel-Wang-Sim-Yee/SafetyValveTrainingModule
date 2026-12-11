using UnityEngine;
using System.Collections;
using Valve.VR.InteractionSystem; // adjust namespace if you're using a different interaction framework

public class Part7_2 : MonoBehaviour
{
    [Header("Triggering Object")]
    [SerializeField] private GameObject object1;
    [Header("Object1 To Hide")]
    [SerializeField] private GameObject object1ToHide;
    [Header("Animator")]
    [SerializeField] private Animator targetAnimator;
    [SerializeField] private string triggerName = "Play";
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip soundEffect;
    [Header("UI Toggle After Delay")]
    [SerializeField] private GameObject uiToDisable;
    [SerializeField] private GameObject uiToEnable;
    [Header("Object To Enable After Delay")]
    [SerializeField] private GameObject objectToEnableAfterDelay;
    [Header("Delay Settings")]
    [SerializeField] private float delay = 5f;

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

            // Play sound
            if (audioSource != null && soundEffect != null)
            {
                audioSource.PlayOneShot(soundEffect);
                Debug.Log("Part7_2 sound played");
            }
            // Hide object1 immediately
            if (object1ToHide != null)
            {
                object1ToHide.SetActive(false);
                Debug.Log("Part7_2 hid Object1");
            }
            // Play animation
            if (targetAnimator != null && !string.IsNullOrEmpty(triggerName))
            {
                targetAnimator.SetTrigger(triggerName);
                Debug.Log("Part7_2 triggered animation");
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
        // Switch UI
        if (uiToDisable != null)
        {
            uiToDisable.SetActive(false);
        }
        if (uiToEnable != null)
        {
            uiToEnable.SetActive(true);
        }
        // Enable object after delay
        if (objectToEnableAfterDelay != null)
        {
            objectToEnableAfterDelay.SetActive(true);
            Debug.Log("Part7_2 enabled object after delay");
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