using UnityEngine;

public class DirtMaterialCleaner : MonoBehaviour
{
    [Header("Dirt Settings")]
    [SerializeField] private Renderer dirtRenderer;
    [SerializeField] private float currentDirt = 1f;
    [SerializeField] private float cleanSpeed = 0.5f;
    [SerializeField] private float fullyCleanThreshold = 0.2f;

    [Header("Optional")]
    [SerializeField] private bool disableOnClean = true;
    [SerializeField] private bool hideRendererOnClean = false;

    private Material dirtMaterial;
    private Color originalColor;

    private bool isCleaned = false;

    private void Start()
    {
        // Auto assign renderer if not set
        if (dirtRenderer == null)
            dirtRenderer = GetComponent<Renderer>();

        if (dirtRenderer == null)
        {
            Debug.LogError("DirtMaterialCleaner: No Renderer found!");
            enabled = false;
            return;
        }

        // Create instance of material (IMPORTANT)
        dirtMaterial = dirtRenderer.material;

        // Handle different shader types
        if (dirtMaterial.HasProperty("_BaseColor"))
            originalColor = dirtMaterial.GetColor("_BaseColor");
        else if (dirtMaterial.HasProperty("_Color"))
            originalColor = dirtMaterial.GetColor("_Color");
        else
            originalColor = Color.white;

        UpdateDirtVisual();
    }

    public void Clean(float amount)
    {
        if (isCleaned) return;

        currentDirt -= amount * cleanSpeed * Time.deltaTime;
        currentDirt = Mathf.Clamp01(currentDirt);

        UpdateDirtVisual();

        if (currentDirt <= fullyCleanThreshold)
        {
            CompleteCleaning();
        }
    }

    private void CompleteCleaning()
    {
        currentDirt = 0f;
        UpdateDirtVisual();

        isCleaned = true;

        // Option 1: hide only the dirt visually
        if (hideRendererOnClean && dirtRenderer != null)
        {
            dirtRenderer.enabled = false;
        }

        // Option 2: disable entire object (for trigger script)
        if (disableOnClean)
        {
            gameObject.SetActive(false);
        }
    }

    private void UpdateDirtVisual()
    {
        Color c = originalColor;
        c.a = currentDirt;

        if (dirtMaterial.HasProperty("_BaseColor"))
            dirtMaterial.SetColor("_BaseColor", c);
        else if (dirtMaterial.HasProperty("_Color"))
            dirtMaterial.SetColor("_Color", c);
    }

    public float GetCleanPercent()
    {
        return 1f - currentDirt;
    }

    public bool IsCleaned()
    {
        return isCleaned;
    }
}