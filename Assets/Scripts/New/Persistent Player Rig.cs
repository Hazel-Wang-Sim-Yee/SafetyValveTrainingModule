using UnityEngine;
using UnityEngine.SceneManagement;

public class PersistentPlayerRig : MonoBehaviour
{
    [Header("Tracked Camera (Head)")]
    [SerializeField] private Transform vrCamera;

    [Header("Spawn Point Tag")]
    [SerializeField] private string spawnPointTag = "PlayerSpawn";

    private void Start()
    {
        MoveToSceneSpawnPoint();
    }

    private void MoveToSceneSpawnPoint()
    {
        GameObject spawnPoint = GameObject.FindGameObjectWithTag(spawnPointTag);

        if (spawnPoint != null)
        {
            MoveRigToPosition(spawnPoint.transform.position, spawnPoint.transform.rotation);
        }
        else
        {
            Debug.LogWarning($"No object tagged '{spawnPointTag}' found in scene '{SceneManager.GetActiveScene().name}' — rig position unchanged.");
        }
    }

    private void MoveRigToPosition(Vector3 targetPosition, Quaternion targetRotation)
    {
        CharacterController cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        if (vrCamera == null)
        {
            transform.position = targetPosition;
            transform.rotation = targetRotation;
        }
        else
        {
            // Preserve tracked camera height — only correct X/Z, never overwrite Y directly
            Vector3 camOffset = transform.position - vrCamera.position;
            Vector3 newRigPosition = new Vector3(
                targetPosition.x + camOffset.x,
                transform.position.y,
                targetPosition.z + camOffset.z
            );
            transform.position = newRigPosition;
            transform.rotation = targetRotation;
        }

        if (cc != null) cc.enabled = true;
    }
}