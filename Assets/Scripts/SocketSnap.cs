using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using Valve.VR.InteractionSystem;

public class SocketSnap : MonoBehaviour
{
    public string socketName;
    public GameObject placedPrefab;
    public bool snapRotationToSocket = true;
    public Vector3 prefabRotation;

    private Transform socketPosition;
    private bool isCollision;
    public bool isGrabbed = false;


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == socketName && isGrabbed)
        {
            isCollision = true;

            MeshRenderer[] renderers = other.GetComponentsInChildren<MeshRenderer>(true);
            foreach (MeshRenderer renderer in renderers)
            {
                renderer.enabled = true;
            }

            if (snapRotationToSocket)
            {
                prefabRotation = other.transform.eulerAngles;
            }
            socketPosition = other.transform;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.name == socketName)
        {
            isCollision = false;

            MeshRenderer[] renderers = other.GetComponentsInChildren<MeshRenderer>(true);
            foreach (MeshRenderer renderer in renderers)
            {
                renderer.enabled = false;
            }
        }
    }

    private void OnAttachedToHand(Hand hand)
    {
        isGrabbed = true;
    }

    private void OnDetachedFromHand()
    {
        isGrabbed = false;
        if (isCollision)
        {
            GetComponent<HoverGlow>().ResetEmission();
            MeshRenderer[] renderers = socketPosition.GetComponentsInChildren<MeshRenderer>(true);
            foreach (MeshRenderer renderer in renderers)
            {
                renderer.enabled = false;
            }
            placedPrefab = Instantiate(placedPrefab, socketPosition.position, Quaternion.identity);
            placedPrefab.transform.rotation = Quaternion.Euler(prefabRotation);
            placedPrefab.GetComponent<Rigidbody>().useGravity = false;
            placedPrefab.GetComponent<Rigidbody>().isKinematic = true;
            Destroy(gameObject);
        }
    }

    public void SocketTP()
    {
        GetComponent<HoverGlow>().ResetEmission();
        placedPrefab = Instantiate(placedPrefab, socketPosition.position, Quaternion.identity);
        placedPrefab.transform.rotation = Quaternion.Euler(prefabRotation);
        placedPrefab.GetComponent<Rigidbody>().useGravity = false;
        placedPrefab.GetComponent<Rigidbody>().isKinematic = true;
        Destroy(gameObject);
    }
}
