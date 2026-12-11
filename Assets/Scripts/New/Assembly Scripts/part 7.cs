using UnityEngine;
using Valve.VR.InteractionSystem; // adjust namespace if you're using a different interaction framework

public class Part7 : MonoBehaviour
{
    [Header("Triggering Objects")]
    [SerializeField] private GameObject object1;
    [SerializeField] private GameObject object2;
    [SerializeField] private GameObject object3;
    [Header("Objects To Activate")]
    [SerializeField] private GameObject objectA;
    [SerializeField] private GameObject objectB;
    [SerializeField] private GameObject objectC;
    [Header("Objects To Hide")]
    [SerializeField] private GameObject object1ToHide;
    [SerializeField] private GameObject object2ToHide;
    [SerializeField] private GameObject object3ToHide;
    [Header("Trigger Zone To Activate When All 3 Are Done")]
    [SerializeField] private GameObject triggerZoneToActivate;
    [Header("UI Toggle When All 3 Are Done")]
    [SerializeField] private GameObject uiToDisable;
    [SerializeField] private GameObject uiToEnable;

    private bool triggered1 = false;
    private bool triggered2 = false;
    private bool triggered3 = false;
    private bool finalTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        GameObject hitObject = other.gameObject;

        if (!triggered1 && IsSameObjectOrChild(hitObject, object1))
        {
            triggered1 = true;
            ReleaseFromHand(hitObject);
            ActivateAndHide(objectA, object1ToHide, "Object1");
            CheckAllTriggered();
            return;
        }
        if (!triggered2 && IsSameObjectOrChild(hitObject, object2))
        {
            triggered2 = true;
            ReleaseFromHand(hitObject);
            ActivateAndHide(objectB, object2ToHide, "Object2");
            CheckAllTriggered();
            return;
        }
        if (!triggered3 && IsSameObjectOrChild(hitObject, object3))
        {
            triggered3 = true;
            ReleaseFromHand(hitObject);
            ActivateAndHide(objectC, object3ToHide, "Object3");
            CheckAllTriggered();
            return;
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

    private void ActivateAndHide(GameObject objectToActivate, GameObject objectToHide, string label)
    {
        if (objectToActivate != null)
        {
            objectToActivate.SetActive(true);
            Debug.Log(label + " activated " + objectToActivate.name);
        }
        if (objectToHide != null)
        {
            objectToHide.SetActive(false);
            Debug.Log(label + " hid " + objectToHide.name);
        }
    }

    private void CheckAllTriggered()
    {
        if (finalTriggered) return;
        if (triggered1 && triggered2 && triggered3)
        {
            finalTriggered = true;
            if (triggerZoneToActivate != null)
            {
                triggerZoneToActivate.SetActive(true);
                Debug.Log("Activated trigger zone: " + triggerZoneToActivate.name);
            }
            if (uiToDisable != null)
            {
                uiToDisable.SetActive(false);
            }
            if (uiToEnable != null)
            {
                uiToEnable.SetActive(true);
            }
            Debug.Log("All 3 objects triggered. UI swapped.");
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