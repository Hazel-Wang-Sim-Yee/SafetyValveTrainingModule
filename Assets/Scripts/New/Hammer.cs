using UnityEngine;
using System.Collections;

public class Hammer : MonoBehaviour
{
    [Header("Triggering Object")]
    [SerializeField] private GameObject object1;

    [Header("Objects To Activate")]
    [SerializeField] private GameObject objectA;
    [SerializeField] private GameObject triggerObjectToActivate;

    [Header("Animation")]
    [SerializeField] private Animator targetAnimator;
    [SerializeField] private string triggerName = "Play";

    [Header("Optional Object To Hide")]
    [SerializeField] private GameObject object1ToHide;

    [Header("UI Switching")]
    [SerializeField] private GameObject uiToDisable;
    [SerializeField] private GameObject uiToEnable;
    [SerializeField] private float uiDelay = 2f;

    [Header("Delayed Disable Object")]
    [SerializeField] private GameObject objectToDisableAfterDelay;
    [SerializeField] private float disableDelay = 2.5f;

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;

        GameObject hitObject = other.gameObject;

        if (IsSameObjectOrChild(hitObject, object1))
        {
            hasTriggered = true;

            // Activate ObjectA
            if (objectA != null)
            {
                objectA.SetActive(true);
                Debug.Log("Object1 triggered ObjectA");
            }

            // Play animation
            if (targetAnimator != null && !string.IsNullOrEmpty(triggerName))
            {
                targetAnimator.SetTrigger(triggerName);
                Debug.Log("Played animation: " + triggerName);
            }

            // Activate next trigger
            if (triggerObjectToActivate != null)
            {
                triggerObjectToActivate.SetActive(true);
                Debug.Log("Activated next trigger object");
            }

            // Hide Object1
            if (object1ToHide != null)
            {
                object1ToHide.SetActive(false);
            }

            // Start UI delay
            StartCoroutine(DelayedUIToggle());

            // Start object disable delay
            StartCoroutine(DisableAfterDelayRoutine());
        }
    }

    private IEnumerator DelayedUIToggle()
    {
        yield return new WaitForSeconds(uiDelay);

        if (uiToDisable != null)
        {
            uiToDisable.SetActive(false);
        }

        if (uiToEnable != null)
        {
            uiToEnable.SetActive(true);
        }
    }

    private IEnumerator DisableAfterDelayRoutine()
    {
        yield return new WaitForSeconds(disableDelay);

        if (objectToDisableAfterDelay != null)
        {
            objectToDisableAfterDelay.SetActive(false);
            Debug.Log("Object disabled after " + disableDelay + " seconds");
        }
    }

    private bool IsSameObjectOrChild(GameObject enteredObject, GameObject targetObject)
    {
        if (enteredObject == null || targetObject == null)
            return false;

        if (enteredObject == targetObject)
            return true;

        return enteredObject.transform.IsChildOf(targetObject.transform);
    }
}