/* Author: Chong Yu Xiang  
 * Filename: SceneController
 * Descriptions: Instance to call on for scene changing
 */

using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public static SceneController instance;

    [SerializeField]
    private float sceneFadeDuration; // Time to fade in/out

    private SceneTransition fade;

    public bool disassemblyModuleCompleted = false; // Flag to track if the disassembly module is completed

    public bool tutorialCompleted = false; // Flag to track if the tutorial is completed

    private void Awake()
    {
        // Do not destroy on load
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }

        fade = GetComponentInChildren<SceneTransition>(); // Get fade canvas
    }

    public void LoadScene(int sceneIndex) // Load scene button
    {
        StartCoroutine(LoadSceneCoroutine(sceneIndex));
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (SceneManager.GetActiveScene().buildIndex == 1)
            {
                StartCoroutine(LoadSceneCoroutine(3));
            }
            else if (SceneManager.GetActiveScene().buildIndex == 3)
            {
                StartCoroutine(LoadSceneCoroutine(0));
            }
            else if (SceneManager.GetActiveScene().buildIndex == 2)
            {
                disassemblyModuleCompleted = true; // Set the flag to true when the disassembly module is completed
                Debug.Log("Disassembly module completed: " + disassemblyModuleCompleted);
                StartCoroutine(LoadSceneCoroutine(1));
            }
            else if (SceneManager.GetActiveScene().buildIndex == 0)
            {
                tutorialCompleted = true; // Set the flag to true when the tutorial is completed
                Debug.Log("Tutorial completed: " + tutorialCompleted);
                StartCoroutine(LoadSceneCoroutine(2));
                
            }
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            StartCoroutine(LoadSceneCoroutine(SceneManager.GetActiveScene().buildIndex));
        }
    }

    private IEnumerator LoadSceneCoroutine(int index)
    {
        yield return fade.FadeInCoroutine(sceneFadeDuration); // Wait for canvas to fade in

        yield return SceneManager.LoadSceneAsync(index); // Load in scene

        yield return fade.FadeOutCoroutine(sceneFadeDuration); // Wait for canvas to fade out
    }
}
