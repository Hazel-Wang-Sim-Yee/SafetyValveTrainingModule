using UnityEngine;
using Valve.VR.InteractionSystem; // adjust namespace if you're using a different interaction framework

public class Part3 : MonoBehaviour
{
    [Header("Correct Triggering Object")]
    [SerializeField] private GameObject object1;
    [Header("Wrong Triggering Objects")]
    [SerializeField] private GameObject[] wrongObjects;
    [Header("Object To Activate")]
    [SerializeField] private GameObject objectA;
    [Header("Additional Objects")]
    [SerializeField] private GameObject objectToActivate;
    [SerializeField] private GameObject objectToDisable;
    [Header("Object1 To Hide (Optional)")]
    [SerializeField] private GameObject object1ToHide;
    [Header("Audio (Wrong Object)")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip wrongObjectSound;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;
        GameObject hitObject = other.gameObject;

        // Correct object
        if (IsSameObjectOrChild(hitObject, object1))
        {
            hasTriggered = true;

            // Release the object from the hand BEFORE hiding/deactivating it
            ReleaseFromHand(hitObject);

            if (objectA != null)
            {
                objectA.SetActive(true);
                Debug.Log("Part3 triggered ObjectA");
            }
            if (objectToActivate != null)
            {
                objectToActivate.SetActive(true);
                Debug.Log("Activated: " + objectToActivate.name);
            }
            if (objectToDisable != null)
            {
                objectToDisable.SetActive(false);
                Debug.Log("Disabled: " + objectToDisable.name);
            }
            if (object1ToHide != null)
            {
                object1ToHide.SetActive(false);
                Debug.Log("Object1 hidden");
            }
            return;
        }

        // Wrong objects
        if (IsInWrongObjects(hitObject))
        {
            if (audioSource != null && wrongObjectSound != null)
            {
                audioSource.PlayOneShot(wrongObjectSound);
                Debug.Log("Wrong object triggered");
            }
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

    private bool IsInWrongObjects(GameObject enteredObject)
    {
        if (wrongObjects == null) return false;
        foreach (GameObject obj in wrongObjects)
        {
            if (obj == null) continue;
            if (enteredObject == obj || enteredObject.transform.IsChildOf(obj.transform))
            {
                return true;
            }
        }
        return false;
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