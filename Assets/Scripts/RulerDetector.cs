using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class RulerDetector : MonoBehaviour
{
    public int measureTime = 1;
    public UnityEvent OnRuler;
    public ObjectPopupFade canvasFade;
    public bool test;

    private void Update()
    {
         if (test)
        {
            StartCoroutine(Measuring());
            test = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "rulerMesh")
        {
            StartCoroutine(Measuring());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.name == "rulerMesh")
        {
            StopAllCoroutines();
        }
    }

    IEnumerator Measuring()
    {
        yield return new WaitForSeconds(measureTime);
        canvasFade.callFadeIn(0.2f);
        OnRuler.Invoke();
    }
}
