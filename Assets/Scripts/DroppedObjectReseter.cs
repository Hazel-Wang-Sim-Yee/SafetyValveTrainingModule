using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DroppedObjectReseter : MonoBehaviour
{
    public Transform teleportPoint;
    public Transform teleportPoint2;
    bool isTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("component"))
        {
            other.transform.position = teleportPoint.position;
            other.transform.rotation = Quaternion.Euler(teleportPoint.eulerAngles);
        }
        else if (other.CompareTag("tool") && !other.GetComponent<SocketSnap>().isGrabbed)
        {
            other.GetComponent<SocketSnap>().SocketTP();
        }
        else if (other.transform.parent.CompareTag("component"))
        {
            other.transform.parent.position = teleportPoint.position;
            other.transform.parent.rotation = Quaternion.Euler(teleportPoint.eulerAngles);
        }
        else if (other.transform.parent.CompareTag("tool") && !isTriggered && !other.GetComponentInParent<SocketSnap>().isGrabbed)
        {
            if (other is MeshCollider)
            {
                if (other.GetComponent<MeshCollider>().isTrigger == false)
                {
                    other.transform.parent.GetComponent<SocketSnap>().SocketTP();
                    isTriggered = true;
                    StartCoroutine(DelayReset());
                }
            }
        }
        else if (other.CompareTag("component2"))
        {
            other.transform.position = teleportPoint2.position;
            other.transform.rotation = Quaternion.Euler(teleportPoint2.eulerAngles);
        }
        else if (other.transform.parent.CompareTag("component2"))
        {
            other.transform.parent.position = teleportPoint.position;
            other.transform.parent.rotation = Quaternion.Euler(teleportPoint.eulerAngles);
        }
    }

    IEnumerator DelayReset()
    {
        yield return new WaitForEndOfFrame();
        isTriggered = false;
    }
}
