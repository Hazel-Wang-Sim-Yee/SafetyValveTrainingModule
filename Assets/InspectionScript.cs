using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InspectionScript : MonoBehaviour
{
    private InspectionZoneScript inspectionZoneScript;
    private BadInspectionZoneScript badInspectionZoneScript;
    [SerializeField] private GameObject NextPage;
    [SerializeField] private GameObject CurrentPage;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip PageClip;
    [SerializeField] private Transform inspectionZoneTransform;
    [SerializeField] private GameObject Player;
    private bool hasTriggered = false;

    private void Start()
    {
        if (Player == null)
        {
            Player = GameObject.FindGameObjectWithTag("Player");
        }
        Player.transform.position = inspectionZoneTransform.position;
        if (audioSource != null && PageClip != null)
        {
            audioSource.clip = PageClip;
            audioSource.loop = false;
            audioSource.Play();
        }
    }

    private void Update()
    {
        if (inspectionZoneScript == null)
        {
            inspectionZoneScript = FindObjectOfType<InspectionZoneScript>();
        }
        if (badInspectionZoneScript == null)
        {
            badInspectionZoneScript = FindObjectOfType<BadInspectionZoneScript>();
        }
        if (inspectionZoneScript != null && badInspectionZoneScript != null)
        {
            if (inspectionZoneScript.correctlyPlaced && badInspectionZoneScript.correctlyPlaced && !hasTriggered)
            {
                Debug.Log("All correct parts are in the inspection zone and all incorrect parts are in the bad inspection zone.");  
                CurrentPage.SetActive(false);
                NextPage.SetActive(true);
                hasTriggered = true;
            }
        }
    }
}
