using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InspectionZoneScript : MonoBehaviour
{
    public static InspectionZoneScript instance;
    [SerializeField] private List<GameObject> correctParts;
    [SerializeField] private int correctCount;
    private int currentCorrectCount = 0;
    public bool correctlyPlaced = false;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip correctSound;
    [SerializeField] private AudioClip incorrectSound;

    private void OnTriggerEnter(Collider other)
    {
        if (correctParts.Contains(other.gameObject))
        {
            currentCorrectCount++;
            audioSource.PlayOneShot(correctSound);
            if (currentCorrectCount == correctCount)
            {
                Debug.Log("All correct parts are in the inspection zone.l");
                correctlyPlaced = true;
            }
        }
        else if (!other.CompareTag("Player") && !IsChildOfTag(other.gameObject, "Player"))
        {
            audioSource.PlayOneShot(incorrectSound);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (correctParts.Contains(other.gameObject))
        {
            currentCorrectCount--;
            if (currentCorrectCount < correctCount)
            {
                Debug.Log("Not all correct parts are in the inspection zone anymore.l");
                correctlyPlaced = false;
            }
        }
    }

    private bool IsChildOfTag(GameObject currentObject, string targetTag)
    {
        Transform currentParent = currentObject.transform.parent;

        // Loop through all parents up to the root of the hierarchy
        while (currentParent != null)
        {
            if (currentParent.CompareTag(targetTag))
            {
                return true; // Found a parent with the target tag
            }
            currentParent = currentParent.parent; // Move up one level
        }

        return false; // No parent with that tag was found
    }
}
