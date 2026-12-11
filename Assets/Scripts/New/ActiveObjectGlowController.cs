using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ActiveChildrenBlinkGlow : MonoBehaviour
{
    [Header("Root Objects To Glow")]
    [SerializeField] private GameObject[] targetObjects;

    [Header("Glow Settings")]
    [SerializeField] private Color glowColor = Color.cyan;
    [SerializeField] private float emissionLevel = 0.15f;
    [SerializeField] private float blinkSpeed = 0.28f;
    [SerializeField] private bool includeInactiveChildren = true;

    private class MaterialEntry
    {
        public Material material;
        public Color originalEmissionColor;
        public bool hadEmissionKeyword;
    }

    private readonly List<MaterialEntry> cachedMaterials = new List<MaterialEntry>();
    private Coroutine blinkCoroutine;
    private bool initialized = false;

    private void Awake()
    {
        CacheMaterials();
    }

    private void OnEnable()
    {
        if (!initialized)
            CacheMaterials();

        StartBlink();
    }

    private void OnDisable()
    {
        StopBlinkAndRestore();
    }

    private void CacheMaterials()
    {
        cachedMaterials.Clear();

        if (targetObjects == null)
        {
            initialized = true;
            return;
        }

        HashSet<Material> seenMaterials = new HashSet<Material>();

        for (int i = 0; i < targetObjects.Length; i++)
        {
            GameObject root = targetObjects[i];
            if (root == null) continue;

            MeshRenderer[] renderers = root.GetComponentsInChildren<MeshRenderer>(includeInactiveChildren);

            for (int r = 0; r < renderers.Length; r++)
            {
                MeshRenderer meshRenderer = renderers[r];
                if (meshRenderer == null) continue;

                Material[] mats = meshRenderer.materials;

                for (int m = 0; m < mats.Length; m++)
                {
                    Material mat = mats[m];
                    if (mat == null) continue;
                    if (!mat.HasProperty("_EmissionColor")) continue;

                    if (seenMaterials.Contains(mat))
                        continue;

                    seenMaterials.Add(mat);

                    MaterialEntry entry = new MaterialEntry
                    {
                        material = mat,
                        originalEmissionColor = mat.GetColor("_EmissionColor"),
                        hadEmissionKeyword = mat.IsKeywordEnabled("_EMISSION")
                    };

                    cachedMaterials.Add(entry);
                }
            }
        }

        initialized = true;
    }

    private void StartBlink()
    {
        if (blinkCoroutine != null)
            StopCoroutine(blinkCoroutine);

        blinkCoroutine = StartCoroutine(BlinkGlow());
    }

    private void StopBlinkAndRestore()
    {
        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
            blinkCoroutine = null;
        }

        RestoreOriginalEmission();
    }

    private IEnumerator BlinkGlow()
    {
        Color targetGlow = glowColor * emissionLevel;

        while (true)
        {
            float pulse = 0.5f + 0.5f * Mathf.Sin(Time.time * blinkSpeed * Mathf.PI * 2f);

            for (int i = 0; i < cachedMaterials.Count; i++)
            {
                MaterialEntry entry = cachedMaterials[i];
                if (entry.material == null) continue;

                entry.material.EnableKeyword("_EMISSION");

                Color newColor = Color.Lerp(entry.originalEmissionColor, targetGlow, pulse);
                entry.material.SetColor("_EmissionColor", newColor);
            }

            yield return null;
        }
    }

    private void RestoreOriginalEmission()
    {
        for (int i = 0; i < cachedMaterials.Count; i++)
        {
            MaterialEntry entry = cachedMaterials[i];
            if (entry.material == null) continue;

            entry.material.SetColor("_EmissionColor", entry.originalEmissionColor);

            if (entry.hadEmissionKeyword)
                entry.material.EnableKeyword("_EMISSION");
            else
                entry.material.DisableKeyword("_EMISSION");
        }
    }

    public void RefreshTargets()
    {
        bool wasRunning = blinkCoroutine != null;

        if (blinkCoroutine != null)
        {
            StopCoroutine(blinkCoroutine);
            blinkCoroutine = null;
        }

        RestoreOriginalEmission();
        CacheMaterials();

        if (isActiveAndEnabled && wasRunning)
            StartBlink();
    }

    public void ForceGlowOn()
    {
        if (blinkCoroutine != null)
            StopCoroutine(blinkCoroutine);

        blinkCoroutine = null;

        Color targetGlow = glowColor * emissionLevel;

        for (int i = 0; i < cachedMaterials.Count; i++)
        {
            MaterialEntry entry = cachedMaterials[i];
            if (entry.material == null) continue;

            entry.material.EnableKeyword("_EMISSION");
            entry.material.SetColor("_EmissionColor", targetGlow);
        }
    }

    public void ForceGlowOff()
    {
        StopBlinkAndRestore();
    }
}