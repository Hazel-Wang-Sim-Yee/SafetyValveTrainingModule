using UnityEngine;
using Valve.VR.InteractionSystem; // adjust namespace if you're using a different interaction framework

public class Part6 : MonoBehaviour
{
    [Header("Triggering Object")]
    [SerializeField] private GameObject object1;
    [Header("Object To Activate")]
    [SerializeField] private GameObject objectA;
    [Header("Object1 To Hide")]
    [SerializeField] private GameObject object1ToHide;
    [Header("Next Trigger To Activate")]
    [SerializeField] private GameObject nextTriggerObject;
    [Header("UI Toggle")]
    [SerializeField] private GameObject uiToDisable;
    [SerializeField] private GameObject uiToEnable;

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

            // Activate objectA
            if (objectA != null)
            {
                objectA.SetActive(true);
                Debug.Log("Part6 activated ObjectA");
            }
            // Hide object1
            if (object1ToHide != null)
            {
                object1ToHide.SetActive(false);
                Debug.Log("Part6 hid Object1");
            }
            // Activate next trigger
            if (nextTriggerObject != null)
            {
                nextTriggerObject.SetActive(true);
                Debug.Log("Part6 activated next trigger");
            }
            // Toggle UI
            if (uiToDisable != null)
            {
                uiToDisable.SetActive(false);
            }
            if (uiToEnable != null)
            {
                uiToEnable.SetActive(true);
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

    private bool IsSameObjectOrChild(GameObject enteredObject, GameObject targetObject)
    {
        if (enteredObject == null || targetObject == null)
            return false;
        if (enteredObject == targetObject)
            return true;
        return enteredObject.transform.IsChildOf(targetObject.transform);
    }
}