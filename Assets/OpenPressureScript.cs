using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpenPressureScript : MonoBehaviour
{
    public static OpenPressureScript instance;
    private Animator switchAnimator;
    public bool isOpen = false;

    private void Start()
    {
        instance = this;
        switchAnimator = GetComponent<Animator>();
    }
    public void OpenPressure()
    {
        if (!isOpen)
        {
            Debug.Log("Open Pressure");
            switchAnimator.SetTrigger("Open Pressure");
            isOpen = !isOpen;
        }
    }
}
