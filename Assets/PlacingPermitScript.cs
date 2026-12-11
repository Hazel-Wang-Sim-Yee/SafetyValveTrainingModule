using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR.InteractionSystem;

public class PlacingPermitScript : MonoBehaviour
{
    [SerializeField] private List<GameObject> itemsToDisable;
    [SerializeField] private List<GameObject> itemsToEnable;
    [SerializeField] private GameObject permitObject;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip successSound;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == permitObject)
        {
            audioSource.PlayOneShot(successSound);
            foreach (GameObject item in itemsToDisable)
            {
                item.SetActive(false);
            }

            foreach (GameObject item in itemsToEnable)
            {
                item.SetActive(true);
            }

            ReleaseFromHand(permitObject);

            permitObject.SetActive(false);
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
