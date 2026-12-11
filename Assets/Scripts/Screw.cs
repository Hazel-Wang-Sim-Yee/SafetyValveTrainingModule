using GLTFast.Schema;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Screw : MonoBehaviour
{
    public bool active;
    public bool unscrew;
    public Animator animator;
    public UnityEvent onScrew;

    private void Start()
    {
        active = true;
    }

    public void activate()
    {
        active  = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "spannerHitbox" && active)
        {
            if (unscrew)
            {
                animator.SetTrigger("unscrew");
            }
            else
            {
                animator.SetTrigger("screw in");
            }
        }
    }

    public void DropNut()
    {
        GetComponent<Animator>().enabled = false;
        onScrew.Invoke();
    }
}
