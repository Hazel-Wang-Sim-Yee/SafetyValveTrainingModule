using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MarkChiselHammer : MonoBehaviour
{
    public MarkChiselHammer link;
    public bool activated = false;
    private int markNum = 1;
    public UnityEvent OnMark1;
    public UnityEvent OnMark2;

    private void Awake()
    {
        link = GameObject.Find("MarkManager").GetComponent<MarkChiselHammer>();
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.name == "chiselHitbox")
        {
            Debug.Log("chisel in");
            if (markNum == 1 && activated)
            {
                OnMark1.Invoke();
                activated = false;
                markNum = 2;
                return;
            }
            else if (markNum == 2 && activated)
            {
                OnMark2.Invoke();
                activated = false;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("hammer");
        if (other.gameObject.name == "hammerHead")
        {
            Debug.Log("hammerJACKPOT");
            link.activated = true;
            link.StartCoroutine(ActivationTimeout());
        }
    }

    IEnumerator ActivationTimeout()
    {
        yield return new WaitForSeconds(0.1f);
        activated = false;
    }
}
