using UnityEngine;
using Valve.VR.InteractionSystem;

public class HoverPopupVR : MonoBehaviour
{
    [Header("Popup UI")]
    [SerializeField] private GameObject popupUI;

    [Header("VR Camera")]
    [SerializeField] private Transform vrCamera;

    private int hoverCount = 0;
    private bool isGrabbed = false;

    private void Start()
    {
        if (popupUI != null)
            popupUI.SetActive(false);

        if (vrCamera == null && Camera.main != null)
        {
            vrCamera = Camera.main.transform;
        }
    }

    private void Update()
    {
        if (popupUI == null || !popupUI.activeInHierarchy || vrCamera == null)
            return;

        // Full rotation toward camera
        Vector3 direction = popupUI.transform.position - vrCamera.position;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            // Lock Y axis (keep current Y)
            Vector3 euler = targetRotation.eulerAngles;
            euler.y = popupUI.transform.eulerAngles.y;

            popupUI.transform.rotation = Quaternion.Euler(euler);
        }
    }

    private void ShowPopup()
    {
        if (popupUI != null)
            popupUI.SetActive(true);
    }

    private void HidePopup()
    {
        if (!isGrabbed && hoverCount == 0 && popupUI != null)
            popupUI.SetActive(false);
    }

    private void OnHandHoverBegin(Hand hand)
    {
        hoverCount++;
        ShowPopup();
    }

    private void OnHandHoverEnd(Hand hand)
    {
        hoverCount = Mathf.Max(0, hoverCount - 1);
        HidePopup();
    }

    private void OnAttachedToHand(Hand hand)
    {
        isGrabbed = true;
        ShowPopup();
    }

    private void OnDetachedFromHand(Hand hand)
    {
        isGrabbed = false;
        HidePopup();
    }
}