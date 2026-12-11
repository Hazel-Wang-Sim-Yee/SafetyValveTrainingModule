using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class equipmentScript : MonoBehaviour
{
    [SerializeField] private AudioClip equipCompleteSound;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private List<GameObject> correctEquipmentList;
    private bool audioPlayed = false;
    void Update()
    {
        correctEquipmentList.RemoveAll(item => item == null);

        if (correctEquipmentList.Count == 0)
        {
            if (audioSource != null && equipCompleteSound != null && !audioPlayed)
            {
                audioSource.clip = equipCompleteSound;
                audioSource.loop = false;
                audioSource.Play();
                audioPlayed = true;
            }
        }
    }
}
