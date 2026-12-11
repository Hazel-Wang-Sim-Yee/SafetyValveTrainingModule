/* Author: Chong Yu Xiang  
 * Filename: HoverGlow
 * Descriptions: Make all materials in multiple meshes glow when hovering over an object in VR
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HoverGlow : MonoBehaviour
{
    public List<MeshRenderer> meshRenderers; // List for meshes

    // Glow settings
    public Color hoverColor = Color.cyan;
    public float fadeDuration = 0.3f;
    public float emissionLevel = 0.15f;

    private List<List<Color>> originalEmissionColors = new List<List<Color>>();
    private Coroutine fadeCoroutine;
    private List<Material[]> cachedMaterials = new List<Material[]>();

    void Start()
    {
        foreach (MeshRenderer renderer in meshRenderers)
        {
            Material[] mats = renderer.materials;
            cachedMaterials.Add(mats);

            List<Color> rendererColors = new List<Color>();
            foreach (Material mat in mats)
            {
                if (mat.HasProperty("_EmissionColor"))
                {
                    mat.EnableKeyword("_EMISSION"); // keep variant
                    rendererColors.Add(mat.GetColor("_EmissionColor"));
                }
                else
                    rendererColors.Add(Color.black);
            }
            originalEmissionColors.Add(rendererColors);
        }
    }

    public void OnHoverEnter() // When hovering over object
    {
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeEmission(hoverColor * emissionLevel));
    }

    public void OnHoverExit() // When exiting hover of an object
    {
        if (fadeCoroutine != null) StopCoroutine(fadeCoroutine);
        fadeCoroutine = StartCoroutine(FadeEmissionToOriginal());
    }

    IEnumerator FadeEmission(Color targetColor)
    {
        float elapsedTime = 0f;

        List<List<Color>> startColors = new List<List<Color>>();
        for (int i = 0; i < meshRenderers.Count; i++)
        {
            List<Color> mats = new List<Color>();
            foreach (Material mat in meshRenderers[i].materials)
                mats.Add(mat.GetColor("_EmissionColor"));
            startColors.Add(mats);
        }

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / fadeDuration;

            for (int i = 0; i < meshRenderers.Count; i++)
            {
                Material[] materials = meshRenderers[i].materials;
                for (int j = 0; j < materials.Length; j++)
                {
                    if (originalEmissionColors[i][j].maxColorComponent > 0f)
                        continue;

                    if (materials[j].HasProperty("_EmissionColor"))
                    {
                        materials[j].EnableKeyword("_EMISSION");

                        materials[j].globalIlluminationFlags =
                            MaterialGlobalIlluminationFlags.RealtimeEmissive;

                        Color newColor = Color.Lerp(startColors[i][j], targetColor, t);
                        materials[j].SetColor("_EmissionColor", newColor);
                    }
                }
            }
            yield return null;
        }
    }

    IEnumerator FadeEmissionToOriginal()
    {
        float elapsedTime = 0f;

        List<List<Color>> startColors = new List<List<Color>>();
        for (int i = 0; i < meshRenderers.Count; i++) 
        {
            List<Color> mats = new List<Color>();
            foreach (Material mat in meshRenderers[i].materials)
                mats.Add(mat.GetColor("_EmissionColor"));
            startColors.Add(mats);
        }

        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / fadeDuration;

            for (int i = 0; i < meshRenderers.Count; i++)
            {
                Material[] materials = meshRenderers[i].materials;
                for (int j = 0; j < materials.Length; j++)
                {
                    if (originalEmissionColors[i][j].maxColorComponent > 0f)
                        continue;

                    if (materials[j].HasProperty("_EmissionColor"))
                    {
                        materials[j].EnableKeyword("_EMISSION");

                        materials[j].globalIlluminationFlags =
                            MaterialGlobalIlluminationFlags.RealtimeEmissive;

                        Color newColor = Color.Lerp(startColors[i][j], originalEmissionColors[i][j], t);
                        materials[j].SetColor("_EmissionColor", newColor);
                    }
                }
            }
            yield return null;
        }
    }

    public void ResetEmission()
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        for (int i = 0; i < meshRenderers.Count; i++)
        {
            Material[] materials = meshRenderers[i].materials;

            for (int j = 0; j < materials.Length; j++)
            {
                if (!materials[j].HasProperty("_EmissionColor"))
                    continue;

                // Restore original emission color
                materials[j].SetColor("_EmissionColor", originalEmissionColors[i][j]);

                // Disable emission if it was originally off
                if (originalEmissionColors[i][j].maxColorComponent == 0f)
                    materials[j].DisableKeyword("_EMISSION");
                else
                    materials[j].EnableKeyword("_EMISSION");
            }
        }
    }
}