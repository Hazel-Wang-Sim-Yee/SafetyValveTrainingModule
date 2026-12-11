using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SubmitDocScript : MonoBehaviour
{
    public static SubmitDocScript instance;
    [SerializeField] private List<GameObject> correctDocList;
    private int incorrectDocCount = 0;
    [SerializeField] private int noOfCorrectDocs;
    private int currentDocCount = 0;
    public bool isSubmissionComplete = false;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip correctSound;
    [SerializeField] private AudioClip incorrectSound;
    private void OnTriggerEnter(Collider other)
    {
        currentDocCount++;
        if (correctDocList.Contains(other.gameObject))
        {
            if (currentDocCount == noOfCorrectDocs && incorrectDocCount == 0)
            {
                isSubmissionComplete = true;
                if (audioSource != null && correctSound != null)
                {
                    audioSource.clip = correctSound;
                    audioSource.loop = false;
                    audioSource.PlayOneShot(correctSound);
                }
            }
        }
        else if (!other.CompareTag("Player") && !IsChildOfTag(other.gameObject, "Player")) // Ignore the player object
        {
            incorrectDocCount++;
            audioSource.PlayOneShot(incorrectSound);
            if (isSubmissionComplete)
            {
                isSubmissionComplete = false;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        currentDocCount--;
        if (correctDocList.Contains(other.gameObject))
        {
            if (currentDocCount < noOfCorrectDocs)
            {
                isSubmissionComplete = false;
            }
        }
        else if (!other.CompareTag("Player") && !IsChildOfTag(other.gameObject, "Player")) // Ignore the player object
        {
            incorrectDocCount--;
            if (currentDocCount == noOfCorrectDocs && incorrectDocCount == 0)
            {
                isSubmissionComplete = true;
                audioSource.PlayOneShot(correctSound);
            }
        }
    }

    public bool IsChildOfTag(GameObject currentObject, string targetTag)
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
