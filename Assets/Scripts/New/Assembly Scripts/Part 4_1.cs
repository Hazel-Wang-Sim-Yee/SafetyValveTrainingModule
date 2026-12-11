using UnityEngine;

public class TwoObjectActiveUITrigger : MonoBehaviour
{
    [Header("Objects To Check")]
    [SerializeField] private GameObject object1;
    [SerializeField] private GameObject object2;

    [Header("UI Toggle")]
    [SerializeField] private GameObject uiToDisable;
    [SerializeField] private GameObject uiToEnable;

    private bool hasTriggered = false;

    private void Update()
    {
        if (hasTriggered) return;

        if (object1 != null && object2 != null)
        {
            if (object1.activeInHierarchy && object2.activeInHierarchy)
            {
                hasTriggered = true;
                TriggerUI();
            }
        }
    }

    private void TriggerUI()
    {
        // Disable UI
        if (uiToDisable != null)
        {
            uiToDisable.SetActive(false);
            Debug.Log("Disabled UI: " + uiToDisable.name);
        }

        // Enable UI
        if (uiToEnable != null)
        {
            uiToEnable.SetActive(true);
            Debug.Log("Enabled UI: " + uiToEnable.name);
        }
    }
}