using UnityEngine;
using Valve.VR.InteractionSystem; // adjust namespace if you're using a different interaction framework

public class OrderedTriggerStep1 : MonoBehaviour
{
    [Header("Correct Triggering Object")]
    [SerializeField] private GameObject object1;
    [Header("Wrong Triggering Objects")]
    [SerializeField] private GameObject[] wrongObjects;
    [Header("Object To Activate")]
    [SerializeField] private GameObject objectA;
    [Header("Next Trigger")]
    [SerializeField] private GameObject triggerBox2;
    [Header("Optional Object To Hide")]
    [SerializeField] private GameObject object1ToHide;
    [Header("Audio (Wrong Object)")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip wrongObjectSound;

    private bool hasTriggered = false;
    private Collider triggerCol;

    private void Awake()
    {
        triggerCol = GetComponent<Collider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;
        GameObject hitObject = other.gameObject;

        // Correct object
        if (IsSameObjectOrChild(hitObject, object1))
        {
            hasTriggered = true;

            // Release the object from the hand BEFORE deactivating/hiding it
            ReleaseFromHand(hitObject);

            if (objectA != null)
            {
                objectA.SetActive(true);
                Debug.Log("Step 1: Object1 triggered ObjectA");
            }
            if (object1ToHide != null)
            {
                object1ToHide.SetActive(false);
            }
            if (triggerBox2 != null)
            {
                triggerBox2.SetActive(true);
                Debug.Log("Step 1: Trigger Box 2 activated");
            }
            if (triggerCol != null)
            {
                triggerCol.enabled = false;
            }
            gameObject.SetActive(false);
            return;
        }

        // Wrong object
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
                return true;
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