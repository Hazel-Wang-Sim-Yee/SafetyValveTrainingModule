using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ValveDisassemblyEnabler : MonoBehaviour
{
    [SerializeField] public bool valveDisassemblyEnabled; // Reference to the valve disassembly scene GameObject
    [SerializeField] private Button valveDisassemblyButton; // Reference to the valve disassembly scene GameObject
    [SerializeField] private List<GameObject> safetyEquipment;
    private SubmitDocScript submitDocScript; // Reference to the SceneController instance
    SceneController sceneController; // Reference to the SceneController instance
    private void Start()
    {
        if (valveDisassemblyButton == null)
        {
            valveDisassemblyEnabled = false; // Disable the valve disassembly scene if the button is not assigned
        }
        if (submitDocScript == null)
        {
            submitDocScript = Object.FindFirstObjectByType<SubmitDocScript>();
        }
        valveDisassemblyButton.interactable = valveDisassemblyEnabled; // Set the button interactability based on the initial state
        sceneController = Object.FindFirstObjectByType<SceneController>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.U)) // Press 'U' to toggle the valve disassembly scene lock/unlock
        {
            valveDisassemblyEnabled = !valveDisassemblyEnabled; // Toggle the state
            valveDisassemblyButton.interactable = valveDisassemblyEnabled; // Update the button interactability
            Debug.Log("Valve Disassembly Scene is now " + (valveDisassemblyEnabled ? "Unlocked" : "Locked"));
        }

        safetyEquipment.RemoveAll(item => item == null);

        if (!SceneController.instance.tutorialCompleted)
        {
            if (submitDocScript != null && submitDocScript.isSubmissionComplete && safetyEquipment.Count == 0)
            {
                valveDisassemblyEnabled = true; // Enable the valve disassembly scene when submission is complete
                valveDisassemblyButton.interactable = true; // Enable the button interactability
            }
            else
            {
                valveDisassemblyEnabled = false; // Disable the valve disassembly scene when submission is not complete
                valveDisassemblyButton.interactable = false; // Disable the button interactability
            }
        }
        else
        {
            valveDisassemblyEnabled = true; // Enable the valve disassembly scene when tutorial is completed
            valveDisassemblyButton.interactable = true; // Enable the button interactability
        }

    }
}
