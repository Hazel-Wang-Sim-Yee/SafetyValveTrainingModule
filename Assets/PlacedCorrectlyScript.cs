using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR.InteractionSystem;

public class PlacedCorrectlyScript : MonoBehaviour
{
    [SerializeField] private GameObject self;
    [SerializeField] private GameObject correctZone;
    [SerializeField] private GameObject toSpawn;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == correctZone)
        {
            Debug.Log("Object placed correctly.");
            toSpawn.SetActive(true);
            ReleaseFromHand(self);
            Destroy(self);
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
}
