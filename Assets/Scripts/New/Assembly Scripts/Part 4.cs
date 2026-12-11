using UnityEngine;
using Valve.VR.InteractionSystem; // adjust namespace if you're using a different interaction framework

public class Part4 : MonoBehaviour
{
    [Header("Triggering Object")]
    [SerializeField] private GameObject object1;
    [Header("Object To Activate")]
    [SerializeField] private GameObject objectA;
    [Header("Objects To Hide")]
    [SerializeField] private GameObject object1ToHide;
    [SerializeField] private GameObject object2ToHide;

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

            // Activate ObjectA
            if (objectA != null)
            {
                objectA.SetActive(true);
                Debug.Log("Part4 activated ObjectA");
            }
            // Hide Object1
            if (object1ToHide != null)
            {
                object1ToHide.SetActive(false);
                Debug.Log("Part4 hid Object1");
            }
            // Hide Object2
            if (object2ToHide != null)
            {
                object2ToHide.SetActive(false);
                Debug.Log("Part4 hid Object2");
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