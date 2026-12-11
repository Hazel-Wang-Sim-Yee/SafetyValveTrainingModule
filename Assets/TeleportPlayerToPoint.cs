using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve.VR.InteractionSystem;

public class TeleportPlayerToPoint : MonoBehaviour
{
    [SerializeField] private GameObject Player;
    [SerializeField] private Transform PointToTp;
    public void Teleport()
    {
        Debug.Log("TeleportPlayerToPoint script is active.");
        if (Player == null)
        {
            Player = GameObject.FindGameObjectWithTag("Player");
        }
        if (PointToTp != null)
        {
            Player.transform.position = PointToTp.position;
        }
    }

}
