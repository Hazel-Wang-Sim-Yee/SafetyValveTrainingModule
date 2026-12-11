using UnityEngine;
using UnityEngine.SceneManagement;

public class DelayedSceneSwitch : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string sceneToLoad;
    [SerializeField] private float delay = 5f;

    public void OnEnable()
    {
        StartCoroutine(SwitchSceneAfterDelay());
    }

    public System.Collections.IEnumerator SwitchSceneAfterDelay()
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(sceneToLoad);
    }
}