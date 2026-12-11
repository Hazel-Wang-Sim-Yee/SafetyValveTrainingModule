using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Valve.VR.InteractionSystem;

public class RollingSpringScript : MonoBehaviour
{
    [SerializeField] private GameObject Spring;
    [SerializeField] private GameObject AnimatedSpring;
    [SerializeField] private GameObject FinalSpring;
    [SerializeField] private Animator SpringAnimator;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == Spring)
        {
            ReleaseFromHand(Spring);
            Spring.SetActive(false);
            AnimatedSpring.SetActive(true);
            SpringAnimator.SetTrigger("Roll");
            Invoke("ActivateFinalSpring", 3f);
        }
    }

    private void ActivateFinalSpring()
    {
        AnimatedSpring.SetActive(false);
        FinalSpring.SetActive(true);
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
