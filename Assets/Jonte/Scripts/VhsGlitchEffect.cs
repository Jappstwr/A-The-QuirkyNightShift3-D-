using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public class VhsGlitchEffect : MonoBehaviour
{
    [Header("Volume")]
    [SerializeField] private Volume vhsVolume;

    [Header("Glitch Timing")]
    [SerializeField] private float fadeInDuration = 0.05f;
    [SerializeField] private float glitchHoldDuration = 0.08f;
    [SerializeField] private float fadeOutDuration = 0.22f;

    [Header("Glitch Strength")]
    [SerializeField] private float bloomMultiplier = 3f;
    [SerializeField] private float chromaticPeak = 0.9f;
    [SerializeField] private float filmGrainPeak = 0.9f;
    [SerializeField] private float vignettePeak = 0.7f;

    private Bloom bloom;
    private ChromaticAberration chromatic;
    private FilmGrain grain;
    private Vignette vignette;

    private float originalBloom;
    private float originalChromatic;
    private float originalGrain;
    private float originalVignette;

    private Coroutine glitchCoroutine;

    [Header("Kloker Distortion")]
    [SerializeField] private float klokerBloom = 2f;
    [SerializeField] private float klokerChromatic = 0.6f;
    [SerializeField] private float klokerGrain = 0.8f;
    [SerializeField] private float klokerVignette = 0.6f;

    private float klokerStrength;
    private float glitchStrength;

    void Awake()
    {
        if (vhsVolume == null)
        {
            Debug.LogError("VHS Volume is missing!");
            return;
        }

        VolumeProfile profile = vhsVolume.profile;

        profile.TryGet(out bloom);
        profile.TryGet(out chromatic);
        profile.TryGet(out grain);
        profile.TryGet(out vignette);

        if (bloom != null)
        {
            originalBloom = bloom.intensity.value;
        }

        if (chromatic != null)
        {
            originalChromatic = chromatic.intensity.value;
        }

        if (grain != null)
        {
            originalGrain = grain.intensity.value;
        }

        if (vignette != null)
        {
            originalVignette = vignette.intensity.value;
        }
    }

    public void TriggerGlitch()
    {
        if (vhsVolume == null)
        {
            return;
        }

        if (glitchCoroutine != null)
        {
            StopCoroutine(glitchCoroutine);
        }

        glitchCoroutine = StartCoroutine(GlitchRoutine());
    }

    IEnumerator GlitchRoutine()
    {
        float elapsed = 0f;

        while (elapsed < fadeInDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / fadeInDuration);

            ApplyGlitch(t);

            yield return null;
        }

        ApplyGlitch(1f);

        yield return new WaitForSeconds(glitchHoldDuration);

        elapsed = 0f;

        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / fadeOutDuration);

            ApplyGlitch(1f - t);

            yield return null;
        }

        ApplyGlitch(0f);

        glitchCoroutine = null;
    }

    void ApplyGlitch(float strength)
    {
        glitchStrength = strength;
        ApplyCombinedEffect();
    }

    void ApplyCombinedEffect()
    {
        float strength = Mathf.Max(glitchStrength, klokerStrength);

        if (bloom != null)
        {
            bloom.intensity.value = Mathf.Lerp(originalBloom, klokerBloom, strength);
        }

        if (chromatic != null)
        {
            chromatic.intensity.value = Mathf.Lerp(originalChromatic, klokerChromatic, strength);
        }

        if (grain != null)
        {
            grain.intensity.value = Mathf.Lerp(originalGrain, klokerGrain, strength);
        }

        if (vignette != null)
        {
            vignette.intensity.value = Mathf.Lerp(originalVignette, klokerVignette, strength);
        }
    }
  
    public void SetKlokerDistortion(float strength)
    {
        klokerStrength = Mathf.Clamp01(strength);
        ApplyCombinedEffect();
    }
}
