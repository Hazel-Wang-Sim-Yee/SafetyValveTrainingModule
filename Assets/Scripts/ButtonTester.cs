using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ButtonTester : MonoBehaviour
{
    public bool testing;
    public UnityEvent onClick;

    void Update()
    {
        if (testing)
        {
            onClick.Invoke();
            testing = false;
        }   
    }
}
