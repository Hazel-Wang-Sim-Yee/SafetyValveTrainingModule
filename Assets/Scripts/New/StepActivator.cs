using UnityEngine;
using Valve.VR.InteractionSystem;

// Attach this to any prop GameObject that has Interactable + Throwable.
// Set active = false by default so it can't be grabbed until its step.
public class StepActivator : MonoBehaviour
{
    private Interactable interactable;
    private Throwable throwable;

    private void Awake()
    {
        interactable = GetComponent<Interactable>();
        throwable = GetComponent<Throwable>();

        // Start locked
        SetActive(false);
    }

    public void Activate()
    {
        SetActive(true);
    }

    private void SetActive(bool state)
    {
        if (interactable != null) interactable.enabled = state;
        if (throwable != null) throwable.enabled = state;
    }
}