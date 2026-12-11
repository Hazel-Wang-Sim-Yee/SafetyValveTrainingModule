using UnityEngine;

public class GlowRedPulseArray : MonoBehaviour
{
    [Header("Objects To Glow")]
    [SerializeField] private GameObject[] objectsToGlow;

    [Header("Disable Glow When This Is Active")]
    [SerializeField] private GameObject disableGlowObject;

    [Header("Glow Settings")]
    [SerializeField] private Color glowColor = Color.red;
    [SerializeField] private float maxIntensity = 5f;
    [SerializeField] private float pulseSpeed = 2f;

    private MaterialPropertyBlock propBlock;

    // This locks the glow OFF permanently once triggered
    private bool glowStopped = false;

    private void Awake()
    {
        propBlock = new MaterialPropertyBlock();
    }

    private void Update()
    {
        // If already stopped, do nothing
        if (glowStopped)
            return;

        // If control object becomes active → stop permanently
        if (disableGlowObject != null && disableGlowObject.activeInHierarchy)
        {
            glowStopped = true;
            DisableGlow();
            return;
        }

        // Normal pulse
        float intensity = Mathf.Lerp(0f, maxIntensity,
            (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f);

        ApplyGlow(intensity);
    }

    private void ApplyGlow(float intensity)
    {
        foreach (GameObject obj in objectsToGlow)
        {
            if (obj == null) continue;

            Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();

            foreach (Renderer rend in renderers)
            {
                rend.GetPropertyBlock(propBlock);

                Color finalColor = glowColor * intensity;
                propBlock.SetColor("_EmissionColor", finalColor);

                rend.SetPropertyBlock(propBlock);

                foreach (Material mat in rend.materials)
                {
                    mat.EnableKeyword("_EMISSION");
                }
            }
        }
    }

    private void DisableGlow()
    {
        foreach (GameObject obj in objectsToGlow)
        {
            if (obj == null) continue;

            Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();

            foreach (Renderer rend in renderers)
            {
                rend.GetPropertyBlock(propBlock);
                propBlock.SetColor("_EmissionColor", Color.black);
                rend.SetPropertyBlock(propBlock);
            }
        }
    }
}