using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class SceneSelectButtons : MonoBehaviour
{
    [Header("Button 1 - Load Scene")]
    [SerializeField] private Button loadSceneButton;
    [SerializeField] private string sceneToLoad;
    [Header("Button 2 - Load Scene")]
    [SerializeField] private Button toggleUIButton;
    [SerializeField] private string sceneToLoad2;
    [Header("Button 3 - Quit")]
    [SerializeField] private Button quitButton;
    [Header("Audio (Optional)")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clickSound;
    [Header("Keyboard Shortcuts")]
    [SerializeField] private bool enableKeyboardTestShortcuts = true;
    private void Start()
    {
        if (loadSceneButton != null)
            loadSceneButton.onClick.AddListener(OnLoadScenePressed);
        if (toggleUIButton != null)
            toggleUIButton.onClick.AddListener(OnToggleUIPressed);
        if (quitButton != null)
            quitButton.onClick.AddListener(OnQuitPressed);
        Debug.Log(loadSceneButton + " " + toggleUIButton + " " + quitButton);
    }
    private void Update()
    {
        if (!enableKeyboardTestShortcuts) return;
        if (Input.GetKeyDown(KeyCode.Alpha1))
            OnLoadScenePressed();
        if (Input.GetKeyDown(KeyCode.Alpha2))
            OnToggleUIPressed();
        if (Input.GetKeyDown(KeyCode.Alpha3))
            OnQuitPressed();
    }
    private void PlayClickSound()
    {
        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }
    private void OnLoadScenePressed()
    {
        PlayClickSound();
        if (!string.IsNullOrEmpty(sceneToLoad))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
        else
        {
            Debug.LogWarning("SceneSelectButtons: No scene name assigned for Load Scene button.");
        }
    }
    private void OnToggleUIPressed()
    {
        PlayClickSound();
        if (!string.IsNullOrEmpty(sceneToLoad2))
        {
            SceneManager.LoadScene(sceneToLoad2);
        }
        else
        {
            Debug.LogWarning("SceneSelectButtons: No scene name assigned for Toggle UI button.");
        }
    }
    private void OnQuitPressed()
    {
        PlayClickSound();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}