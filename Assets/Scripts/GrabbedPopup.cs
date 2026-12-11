using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR.InteractionSystem;

public class GrabbedPopup : MonoBehaviour
{
    public string popupName;
    private bool isGrabbed = false;


    private void OnAttachedToHand(Hand hand)
    {
        Debug.Log("show");
        isGrabbed = true;
    }

    private void OnDetachedFromHand(Hand hand)
    {
        Debug.Log("hide");
        isGrabbed = false;
        GameObject.Find(popupName).transform.position = new Vector3(0, -90, 0);
    }

    private void Update()
    {
        if (isGrabbed)
        {
            //Debug.Log(GameObject.Find(popupName));
            GameObject.Find(popupName).transform.position = gameObject.transform.position;
        }
    }
}
