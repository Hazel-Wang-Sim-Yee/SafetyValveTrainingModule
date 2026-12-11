/* Author: Hazel Wang Sim Yee
 * Filename: ValveAssemblyEnabler   
 * Descriptions: To lock and unlock valve assembly scene in main menu
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ValveAssemblyEnabler : MonoBehaviour
{

    [SerializeField] public bool valveAssemblyEnabled; // Reference to the valve assembly scene GameObject
    [SerializeField] private Button valveAssemblyButton; // Reference to the valve assembly scene GameObject
    private SceneController sceneController; // Reference to the SceneController instance
    private void Awake()
    {
        if (valveAssemblyButton == null)
        {
            valveAssemblyEnabled = false; // Disable the valve assembly scene if the button is not assigned
        }
        if (sceneController == null)
        {
            sceneController = Object.FindFirstObjectByType<SceneController>();
            Debug.Log(sceneController.disassemblyModuleCompleted);
        }
        valveAssemblyEnabled = sceneController.disassemblyModuleCompleted; // Set the initial state based on the SceneController's disassemblyModuleCompleted flag
        valveAssemblyButton.interactable = valveAssemblyEnabled; // Set the button interactability based on the initial state
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.U)) // Press 'U' to toggle the valve assembly scene lock/unlock
        {
            valveAssemblyEnabled = !valveAssemblyEnabled; // Toggle the state
            valveAssemblyButton.interactable = valveAssemblyEnabled; // Update the button interactability
            sceneController.disassemblyModuleCompleted = valveAssemblyEnabled; // Update the disassembly module completion status
            Debug.Log("Valve Assembly Scene is now " + (valveAssemblyEnabled ? "Unlocked" : "Locked"));
        }
    }
}
