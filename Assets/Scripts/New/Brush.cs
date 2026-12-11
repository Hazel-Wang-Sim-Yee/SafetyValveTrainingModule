using UnityEngine;

public class CleaningBrush : MonoBehaviour
{
    [SerializeField] private float cleaningPower = 1f;
    [SerializeField] private GameObject faceShield;
    [SerializeField] private GameObject earplugs;
    [SerializeField] private GameObject hurtUI;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip cleaningSound;
    [SerializeField] private AudioClip bothWarningSound;
    [SerializeField] private AudioClip faceShieldWarningSound;
    [SerializeField] private AudioClip earplugsWarningSound;

    [Header("Particles")]
    [SerializeField] private ParticleSystem sparksParticles;

    private bool isCleaning = false;

    private void OnTriggerStay(Collider other)
    {
        DirtMaterialCleaner dirt = other.GetComponent<DirtMaterialCleaner>();

        if (dirt != null)
        {
            if (hurtUI != null && hurtUI.activeInHierarchy == false)
            {
                dirt.Clean(cleaningPower);
            }
            StartCleaningEffects();
        }
        
    }

    private void OnTriggerExit(Collider other)
    {
        DirtMaterialCleaner dirt = other.GetComponent<DirtMaterialCleaner>();

        if (dirt != null)
        {
            StopCleaningEffects();
        }
    }

    private void StartCleaningEffects()
    {
        if (!isCleaning)
        {
            isCleaning = true;

            if (audioSource != null && cleaningSound != null)
            {
                audioSource.clip = cleaningSound;
                audioSource.loop = true;
                audioSource.Play();
            }

            if (sparksParticles != null && !sparksParticles.isPlaying)
            {
                sparksParticles.Play();
            }

            if (faceShield != null || earplugs != null)
            {
                Debug.Log("Face shield or earplugs are unequipped, now showing hurt UI.");
                hurtUI.SetActive(true);
                if (faceShield != null && earplugs != null)
                {
                    audioSource.clip = bothWarningSound;
                    audioSource.loop = false;
                    audioSource.Play();
                }
                else if (faceShield != null)
                {
                    audioSource.clip = faceShieldWarningSound;
                    audioSource.loop = false;
                    audioSource.Play();
                }
                else if (earplugs != null)
                {
                    audioSource.clip = earplugsWarningSound;
                    audioSource.loop = false;
                    audioSource.Play();
                }
            }
        }
    }

    private void StopCleaningEffects()
    {
        if (!isCleaning) return;

        isCleaning = false;

        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }

        if (sparksParticles != null && sparksParticles.isPlaying)
        {
            sparksParticles.Stop();
        }
        if (hurtUI != null && hurtUI.activeInHierarchy == true)
        {
            hurtUI.SetActive(false);
            Debug.Log("Hurt UI is active, now hiding it.");
        }
    }
}