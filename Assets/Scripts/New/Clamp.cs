using UnityEngine;
using Valve.VR.InteractionSystem; // adjust namespace if you're using a different interaction framework

public class Clamp : MonoBehaviour
{
    [Header("Correct Triggering Object")]
    [SerializeField] private GameObject object1;
    [Header("Wrong Triggering Objects")]
    [SerializeField] private GameObject[] wrongObjects;
    [Header("Objects To Activate")]
    [SerializeField] private GameObject objectA;
    [SerializeField] private GameObject triggerObjectToActivate;
    [Header("Optional Object To Hide")]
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
                Debug.Log("Object1 triggered ObjectA");
            }
            if (triggerObjectToActivate != null)
            {
                triggerObjectToActivate.SetActive(true);
                Debug.Log("Activated next trigger object");
            }
            if (object1ToHide != null)
            {
                object1ToHide.SetActive(false);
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