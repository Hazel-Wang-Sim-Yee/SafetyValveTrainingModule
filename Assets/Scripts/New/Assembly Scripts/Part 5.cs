using UnityEngine;
using Valve.VR.InteractionSystem; // adjust namespace if you're using a different interaction framework

public class Part5 : MonoBehaviour
{
    [Header("Triggering Objects")]
    [SerializeField] private GameObject object1;
    [SerializeField] private GameObject object2;
    [SerializeField] private GameObject object3;
    [SerializeField] private GameObject object4;
    [Header("Objects To Activate")]
    [SerializeField] private GameObject objectA;
    [SerializeField] private GameObject objectB;
    [SerializeField] private GameObject objectC;
    [SerializeField] private GameObject objectD;
    [Header("Objects To Hide")]
    [SerializeField] private GameObject object1ToHide;
    [SerializeField] private GameObject object2ToHide;
    [SerializeField] private GameObject object3ToHide;
    [SerializeField] private GameObject object4ToHide;
    [Header("Final Object To Activate")]
    [SerializeField] private GameObject finalObjectToActivate;
    [Header("UI Toggle")]
    [SerializeField] private GameObject uiToDisable;
    [SerializeField] private GameObject uiToEnable;

    private bool triggered1 = false;
    private bool triggered2 = false;
    private bool triggered3 = false;
    private bool triggered4 = false;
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
        if (!triggered4 && IsSameObjectOrChild(hitObject, object4))
        {
            triggered4 = true;
            ReleaseFromHand(hitObject);
            ActivateAndHide(objectD, object4ToHide, "Object4");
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
            Debug.Log(label + " triggered " + objectToActivate.name);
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
        if (triggered1 && triggered2 && triggered3 && triggered4)
        {
            finalTriggered = true;
            if (finalObjectToActivate != null)
            {
                finalObjectToActivate.SetActive(true);
                Debug.Log("All objects triggered. Final object activated.");
            }
            if (uiToDisable != null)
            {
                uiToDisable.SetActive(false);
            }
            if (uiToEnable != null)
            {
                uiToEnable.SetActive(true);
            }
            Debug.Log("UI toggled after all 4 objects were triggered.");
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