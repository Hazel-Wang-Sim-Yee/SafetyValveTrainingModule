using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR.InteractionSystem;

public class safetyShieldScript : MonoBehaviour
{
    [SerializeField] private GameObject moveableShield;
    [SerializeField] private GameObject shieldCopy;
    [SerializeField] private GameObject shieldHighlight;
    [SerializeField] private GameObject guideArrow;
    [SerializeField] private List<GameObject> areaCheckGameObjects;
    [SerializeField] private List<GameObject> nextStep;
    [SerializeField] private List<GameObject> toDisable;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "shield")
        {
            ReleaseFromHand(other.gameObject);
            moveableShield.SetActive(false);
            shieldHighlight.SetActive(false);
            guideArrow.SetActive(false);
            shieldCopy.SetActive(true);
            if (areaCheckGameObjects[0].activeInHierarchy && areaCheckGameObjects[1].activeInHierarchy && areaCheckGameObjects[2].activeInHierarchy && areaCheckGameObjects[3].activeInHierarchy && areaCheckGameObjects[4].activeInHierarchy)
                {
                    foreach (GameObject step in nextStep)
                    {
                        step.SetActive(true);
                    }
                    foreach (GameObject obj in toDisable)
                    {
                        obj.SetActive(false);
                    }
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
}
