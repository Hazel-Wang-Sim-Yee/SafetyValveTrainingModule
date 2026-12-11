using UnityEngine;
using System.Collections;
using Valve.VR;
using Valve.VR.InteractionSystem;
using TMPro;

public class PressureValveVR : MonoBehaviour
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
    [SerializeField] private Transform playerToTeleport;
    [SerializeField] private Transform teleportPoint;

    [SerializeField] private GameObject uiToDisable;
    [SerializeField] private GameObject uiToEnable;

    [SerializeField] private GameObject objectToActivate;

    [Header("Fade Transition")]
    [SerializeField] private CanvasGroup fadeCanvasGroup;
    [SerializeField] private float fadeDuration = 1f;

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

    private void Awake()
    {
        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.alpha = 0f;
            fadeCanvasGroup.gameObject.SetActive(true);
        }
    }

    private void Start()
    {
        pressure = startingPressure;

        lockedPosition = transform.position;
        lockedRotation = transform.rotation;

        UpdateValveVisual();
    }

    // Hover fires purely from proximity (Interactable + Collider), no grab/attach needed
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

        // Keep valve fixed
        transform.position = lockedPosition;
        transform.rotation = lockedRotation;

        // Grab-button-held-while-hovering check (replaces attach/detach)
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
            isGrabbed = false;
            currentHand = null;
        }

        // VR control
        if (isGrabbed && currentHand != null)
        {
            changed = UpdatePressureFromHandTwist();
        }

        // Editor mouse control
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

        UpdateValveVisual();
    }

    private void OnMouseDown()
    {
        if (!enableMouseControl) return;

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
        if (stateCoroutine != null)
        {
            StopCoroutine(stateCoroutine);
        }

        stateCoroutine = StartCoroutine(StateAfterDelay());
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

        // Too Low
        if (pressure < correctMin)
        {
            pressure = startingPressure;
            UpdateValveVisual();

            PlaySound(tooLowSound);
            Debug.Log("Pressure reset because it was too low.");
        }
        // Too High
        else if (pressure > correctMax)
        {
            pressure = startingPressure;
            UpdateValveVisual();

            PlaySound(tooHighSound);
            Debug.Log("Pressure reset because it was too high.");
        }
        // Correct
        else
        {
            PlaySound(correctSound);

            pressureText.text = "0 psi";

            // Fade to black
            if (fadeCanvasGroup != null)
            {
                yield return StartCoroutine(FadeCanvas(0f, 1f));
            }

            // Teleport player (camera alignment handled by another script)
            if (playerToTeleport != null && teleportPoint != null)
            {
                CharacterController cc = playerToTeleport.GetComponent<CharacterController>();

                if (cc != null)
                    cc.enabled = false;

                playerToTeleport.position = teleportPoint.position;
                playerToTeleport.rotation = teleportPoint.rotation;

                if (cc != null)
                    cc.enabled = true;
            }

            // Toggle UI
            if (uiToDisable != null)
                uiToDisable.SetActive(false);

            if (uiToEnable != null)
                uiToEnable.SetActive(true);

            // Activate object
            if (objectToActivate != null)
                objectToActivate.SetActive(true);

            yield return new WaitForSeconds(0.15f);

            // Fade back in
            if (fadeCanvasGroup != null)
            {
                yield return StartCoroutine(FadeCanvas(1f, 0f));
            }

            Debug.Log("Correct pressure held for " + delay + " seconds.");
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

    private IEnumerator FadeCanvas(float start, float end)
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / fadeDuration);
            fadeCanvasGroup.alpha = Mathf.Lerp(start, end, t);
            yield return null;
        }

        fadeCanvasGroup.alpha = end;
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