using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyGameObject : MonoBehaviour
{
    private GameObject gameObjectToDestroy;
    [SerializeField] private AudioClip equipSound;

    void Start()
    {
        gameObjectToDestroy = this.gameObject;
        AudioSource.PlayClipAtPoint(equipSound, transform.position);
        Destroy(gameObjectToDestroy);
    }
}
