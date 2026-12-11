using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR.InteractionSystem;

public class barriersScript : MonoBehaviour
{
    [SerializeField] private List<GameObject> moveableBarriers;
    [SerializeField] private GameObject barrierCopy;
    [SerializeField] private GameObject barrierHighlight;
    [SerializeField] private GameObject guideArrow;
    [SerializeField] private List<GameObject> otherArrows;
    [SerializeField] private List<GameObject> areaCheckGameObjects;
    [SerializeField] private List<GameObject> nextStep;
    [SerializeField] private List<GameObject> toDisable;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == moveableBarriers[0] || other.gameObject == moveableBarriers[1] || other.gameObject == moveableBarriers[2] || other.gameObject == moveableBarriers[3])
        {
            if (barrierCopy.activeInHierarchy == false)
            {
                ReleaseFromHand(other.gameObject);
                other.gameObject.SetActive(false);
                barrierHighlight.SetActive(false);
                Destroy(guideArrow);
                otherArrows.RemoveAll(item => item == null);
                foreach (GameObject arrow in otherArrows)
                {
                    arrow.SetActive(false);
                }
                barrierCopy.SetActive(true);
                
            }
            
        }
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
