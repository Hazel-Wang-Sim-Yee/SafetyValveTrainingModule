using UnityEngine;
using UnityEngine.SceneManagement;
using Valve.VR.InteractionSystem;

public class SkipToSceneVR : MonoBehaviour
{
    [Header("Scene To Load")]
    [SerializeField] private string sceneName;

    [Header("Editor Testing")]
    [SerializeField] private bool enableMouseClick = true;

    private bool hasTriggered = false;

    // ===== UI BUTTON SUPPORT =====
    public void Skip()
    {
        LoadScene();
    }

    // ===== MOUSE CLICK (EDITOR) =====
    private void OnMouseDown()
    {
        if (!enableMouseClick) return;
        LoadScene();
    }

    // ===== VR INTERACTION (GRAB / USE) =====
    private void OnAttachedToHand(Hand hand)
    {
        LoadScene();

        // Optional: instantly release so it behaves like a button
        hand.DetachObject(gameObject);
    }

    // ===== MAIN LOGIC =====
    private void LoadScene()
    {
        if (hasTriggered) return;
        hasTriggered = true;

        if (!string.IsNullOrEmpty(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogWarning("Scene name not set.");
        }
    }
}