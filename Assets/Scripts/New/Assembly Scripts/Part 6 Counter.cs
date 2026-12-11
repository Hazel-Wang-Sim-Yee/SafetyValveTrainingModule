using UnityEngine;
using TMPro;
using System.Collections;

public class UICountUpMM : MonoBehaviour
{
    [Header("UI Text")]
    [SerializeField] private TextMeshProUGUI textUI;

    [Header("Settings")]
    [SerializeField] private float targetValue = 43f;
    [SerializeField] private float duration = 5f;
    [SerializeField] private string unit = "mm";

    private Coroutine countRoutine;

    public void StartCountUp()
    {
        if (countRoutine != null)
        {
            StopCoroutine(countRoutine);
        }

        countRoutine = StartCoroutine(CountUp());
    }

    private IEnumerator CountUp()
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            float currentValue = Mathf.Lerp(0f, targetValue, t);

            if (textUI != null)
            {
                textUI.text = Mathf.RoundToInt(currentValue) + unit;
            }

            yield return null;
        }

        if (textUI != null)
        {
            textUI.text = targetValue.ToString("0") + unit;
        }

        countRoutine = null;
    }
}