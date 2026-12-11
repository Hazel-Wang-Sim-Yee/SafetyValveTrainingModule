/* Author: Chong Yu Xiang  
 * Filename: MenuController
 * Descriptions: General UI menu functions
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MenuController : MonoBehaviour
{
    public static MenuController instance;
    public AudioSource UISFX;
    public List<GameObject> stepsPages;
    private int currentPage = 0;
    public GameObject moduleManager;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        StartModule();
    }

    // For scene changing buttons
    public void SelectScene(int sceneIndex)
    {
        // Telll scene controller to load scene with fade transition
        SceneController.instance.LoadScene(sceneIndex);
    }

    // Button sounds
    public void PlaySound()
    {
        UISFX.Play();
    }

    // Switching pages
    public void NextPage()
    {
        stepsPages[currentPage].SetActive(false);
        currentPage++;
        stepsPages[currentPage].SetActive(true);
    }

    public void StartModule()
    {
        moduleManager.SendMessage("StartModule");
    }
}
