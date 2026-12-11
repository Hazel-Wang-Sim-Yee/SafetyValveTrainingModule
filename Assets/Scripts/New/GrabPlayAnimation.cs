using UnityEngine;
using Valve.VR.InteractionSystem;

public class GrabPlayAnimation : MonoBehaviour
{
    [Header("Animator")]
    [SerializeField] private Animator targetAnimator;
    [SerializeField] private string triggerName = "Play";

    [Header("Object To Enable")]
    [SerializeField] private GameObject objectToEnable;

    [Header("UI Switching")]
    [SerializeField] private GameObject uiToDisable;
    [SerializeField] private GameObject uiToEnable;

    [Header("Editor Testing")]
    [SerializeField] private bool enableMouseClick = true;

    [SerializeField] private Interactable interactable;

    private bool hasPlayed = false;
    private Hand hoveringHand;

    private void Awake()
    {
        interactable = GetComponent<Interactable>();
    }

    private void Update()
    {
        // ===== BUTTON-STYLE TRIGGER CLICK =====
        if (hoveringHand != null)
        {
            if (hoveringHand.grabPinchAction.GetStateDown(hoveringHand.handType))
            {
                TriggerInteraction();
            }
        }
    }

    // ===== VR HOVER (for button-style click) =====
    private void OnHandHoverBegin(Hand hand)
    {
        hoveringHand = hand;
    }

    private void OnHandHoverEnd(Hand hand)
    {
        if (hoveringHand == hand)
            hoveringHand = null;
    }

    // ===== VR GRAB =====
    private void OnAttachedToHand(Hand hand)
    {
        // Release from the hand FIRST, before anything gets disabled
        hand.DetachObject(gameObject);
        hand.HoverUnlock(interactable);
        TriggerInteraction();
    }

    // ===== MOUSE CLICK (EDITOR) =====
    private void OnMouseDown()
    {
        if (!enableMouseClick) return;
        TriggerInteraction();
    }

    // ===== MAIN LOGIC =====
    private void TriggerInteraction()
    {
        if (hasPlayed) return;
        hasPlayed = true;

        // Play animation
        if (targetAnimator != null && !string.IsNullOrEmpty(triggerName))
        {
            targetAnimator.SetTrigger(triggerName);
            Debug.Log("Interaction triggered → Animation playing");
        }

        // Enable another object
        if (objectToEnable != null)
        {
            objectToEnable.SetActive(true);
            Debug.Log("Enabled object: " + objectToEnable.name);
        }

        // ===== UI TOGGLE =====
        if (uiToDisable != null)
        {
            uiToDisable.SetActive(false);
            Debug.Log("Disabled UI: " + uiToDisable.name);
        }

        if (uiToEnable != null)
        {
            uiToEnable.SetActive(true);
            Debug.Log("Enabled UI: " + uiToEnable.name);
        }

        // Disable this object
        DisableObject();
    }

    public void DisableObject()
    {
        gameObject.SetActive(false);
    }
}