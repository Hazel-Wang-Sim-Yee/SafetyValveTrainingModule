using UnityEngine;
using System.Collections;
using Valve.VR;
using Valve.VR.InteractionSystem;
using TMPro;

public class PressureValveVR_Reset : MonoBehaviour
{
    [Header("Pressure Settings")]
    [SerializeField] private float pressure = 50f;
    [SerializeField] private float minPressure = 0f;
    [SerializeField] private float maxPressure = 100f;
    [SerializeField] private float startingPressure = 0f;

    [Header("Correct Range")]
    [SerializeField] private float correctMin = 40f;
    [SerializeField] private float correctMax = 60f;

    [Header("Valve Visual")]
    [SerializeField] private Transform valveWheel;
    [SerializeField] private float minRotationZ = 0f;
    [SerializeField] private float maxRotationZ = 270f;
    [SerializeField] private float twistSensitivity = 1f;

    [Header("Other Valve Settings")]
    [SerializeField] private TextMeshProUGUI pressureText;
    [SerializeField] private float targetPressure = 20f;


    [Header("Editor Mouse Control")]
    [SerializeField] private bool enableMouseControl = true;
    [SerializeField] private float mouseSensitivity = 0.5f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip tooLowSound;
    [SerializeField] private AudioClip tooHighSound;
    [SerializeField] private AudioClip correctSound;
    [SerializeField] private AudioClip popSound;

    [Header("Delay Settings")]
    [SerializeField] private float delay = 4f;

    [Header("Success Actions")]
    [SerializeField] private GameObject uiToDisable;
    [SerializeField] private GameObject uiToEnable;
    [SerializeField] private GameObject objectToActivate;
    [SerializeField] private GameObject objectToDeactivate;

    private Hand hoveringHand;
    private Hand currentHand;
    private bool isGrabbed = false;
    private float lastHandTwistAngle;

    private bool isMouseDragging = false;
    private Vector3 lastMousePosition;

    private Coroutine stateCoroutine;
    private bool hasBeenTouched = false;

    private Vector3 lockedPosition;
    private Quaternion lockedRotation;

    private OpenPressureScript openPressureScript;
    private bool notOpen = false;

    private void Start()
    {
        pressure = startingPressure;

        lockedPosition = transform.position;
        lockedRotation = transform.rotation;

        UpdateValveVisual();
        if (openPressureScript == null)
        {
            openPressureScript = OpenPressureScript.instance;
        }
    }

    // Hover fires purely from proximity (Interactable + Collider), no grab button needed
    private void OnHandHoverBegin(Hand hand)
    {
        hoveringHand = hand;
    }

    private void OnHandHoverEnd(Hand hand)
    {
        if (hoveringHand == hand)
            hoveringHand = null;
    }

    private void Update()
    {
        bool changed = false;

        // Keep the valve visually locked in place at all times
        transform.position = lockedPosition;
        transform.rotation = lockedRotation;

        // While hovering, check if the grab button is actually held down
        if (hoveringHand != null)
        {
            bool grabHeld = hoveringHand.grabGripAction != null &&
                            hoveringHand.grabGripAction.GetState(hoveringHand.handType);

            if (grabHeld && !isGrabbed)
            {
                isGrabbed = true;
                currentHand = hoveringHand;
                hasBeenTouched = true;
                lastHandTwistAngle = GetHandTwistAngle(currentHand);
                RestartStateTimer();
            }
            else if (!grabHeld && isGrabbed && currentHand == hoveringHand)
            {
                isGrabbed = false;
                currentHand = null;
            }
        }
        else if (isGrabbed)
        {
            // Hand left hover range while still "grabbing" � release
            isGrabbed = false;
            currentHand = null;
        }

        if (isGrabbed && currentHand != null)
        {
            changed = UpdatePressureFromHandTwist();
        }

        if (enableMouseControl && isMouseDragging)
        {
            if (Input.GetMouseButton(0))
            {
                float deltaX = Input.mousePosition.x - lastMousePosition.x;

                if (Mathf.Abs(deltaX) > 0.01f)
                {
                    pressure += deltaX * mouseSensitivity;
                    pressure = Mathf.Clamp(pressure, minPressure, maxPressure);

                    lastMousePosition = Input.mousePosition;
                    changed = true;
                }
            }
            else
            {
                isMouseDragging = false;
            }
        }

        if (changed && hasBeenTouched)
        {
            RestartStateTimer();
        }

        openPressureScript = OpenPressureScript.instance;

        if (notOpen && openPressureScript != null && openPressureScript.isOpen)
        {
            notOpen = false;
            RestartStateTimer();
        }

        UpdateValveVisual();
    }

    private void OnMouseDown()
    {
        if (!enableMouseControl)
            return;

        hasBeenTouched = true;
        isMouseDragging = true;
        lastMousePosition = Input.mousePosition;

        RestartStateTimer();
    }

    private bool UpdatePressureFromHandTwist()
    {
        float currentAngle = GetHandTwistAngle(currentHand);
        float deltaAngle = Mathf.DeltaAngle(lastHandTwistAngle, currentAngle);

        if (Mathf.Abs(deltaAngle) < 0.01f)
            return false;

        pressure += deltaAngle * twistSensitivity;
        pressure = Mathf.Clamp(pressure, minPressure, maxPressure);

        lastHandTwistAngle = currentAngle;
        return true;
    }

    private float GetHandTwistAngle(Hand hand)
    {
        if (hand == null)
            return 0f;

        Vector3 localForward = transform.InverseTransformDirection(hand.transform.forward);
        return Mathf.Atan2(localForward.y, localForward.x) * Mathf.Rad2Deg;
    }

    private void RestartStateTimer()
    {
        Debug.Log(openPressureScript.isOpen ? "Valve is open. Restarting state timer." : "Valve is not open. State timer will not start.");
        if (stateCoroutine != null)
        {
            StopCoroutine(stateCoroutine);
        }

        if (openPressureScript != null && openPressureScript.isOpen && !notOpen)
        {
            stateCoroutine = StartCoroutine(StateAfterDelay());
        }
        else
        {
            notOpen = true;
        }
    }

    private IEnumerator StateAfterDelay()
    {
        if (pressure > correctMin && pressure < correctMax)
        {
            float elapsed = 0f;

            while (elapsed < delay)
            {
                elapsed += Time.deltaTime;

                float t = Mathf.Clamp01(elapsed / delay);
                float currentValue = Mathf.Lerp(0f, targetPressure, t);

                if (pressureText != null)
                {
                    pressureText.text = Mathf.RoundToInt(currentValue) + "psi";
                }

                yield return null;
            }

            PlaySound(popSound);

            if (pressureText != null)
            {
                pressureText.text = targetPressure.ToString("0") + "psi";
            }
        }
        yield return new WaitForSeconds(delay);

        if (pressure < correctMin)
        {
            pressure = startingPressure;
            UpdateValveVisual();

            PlaySound(tooLowSound);
            Debug.Log("Pressure reset because it was too low.");
        }
        else if (pressure > correctMax)
        {
            pressure = startingPressure;
            UpdateValveVisual();

            PlaySound(tooHighSound);
            Debug.Log("Pressure reset because it was too high.");
        }
        else
        {
            PlaySound(correctSound);

            pressure = startingPressure;
            UpdateValveVisual();

            if (uiToDisable != null)
                uiToDisable.SetActive(false);

            if (uiToEnable != null)
                uiToEnable.SetActive(true);

            if (objectToActivate != null)
                objectToActivate.SetActive(true);

            if (objectToDeactivate != null)
                objectToDeactivate.SetActive(false);

            pressureText.text = "0 psi";

            Debug.Log("Correct pressure held for " + delay + " seconds. Pressure reset.");
        }

        stateCoroutine = null;
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    private void UpdateValveVisual()
    {
        if (valveWheel == null)
            return;

        float t = Mathf.InverseLerp(minPressure, maxPressure, pressure);
        float zRot = Mathf.Lerp(minRotationZ, maxRotationZ, t);

        valveWheel.localRotation = Quaternion.Euler(0f, 0f, zRot);
    }
}