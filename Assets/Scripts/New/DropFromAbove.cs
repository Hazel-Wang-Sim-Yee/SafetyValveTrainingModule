using UnityEngine;
using System.Collections;

public class DropFromAbove : MonoBehaviour
{
    [Header("Drop Settings")]
    [SerializeField] private float dropHeight = 2f;
    [SerializeField] private float dropDuration = 0.5f;

    private Vector3 targetPosition;

    private void OnEnable()
    {
        // Store original position (where it should land)
        targetPosition = transform.position;

        // Move object up by dropHeight
        transform.position = targetPosition + Vector3.up * dropHeight;

        // Start drop
        StartCoroutine(Drop());
    }

    private IEnumerator Drop()
    {
        float elapsed = 0f;
        Vector3 startPosition = transform.position;

        while (elapsed < dropDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / dropDuration);

            // Smooth fall (ease-out)
            t = 1f - Mathf.Pow(1f - t, 3f);

            transform.position = Vector3.Lerp(startPosition, targetPosition, t);

            yield return null;
        }

        // Ensure exact final position
        transform.position = targetPosition;
    }
}