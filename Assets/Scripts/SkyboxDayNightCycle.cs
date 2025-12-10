using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class SkyboxDayNightCycle : MonoBehaviour
{
    [Header("Skyboxes")]
    public Material[] daySkyboxes;    // 6 materials (sun + sunless)
    public Material[] nightSkyboxes;  // 3 materials (moon + moonless)

    [Header("Settings")]
    [Tooltip("Total time (in seconds) for one full day-night cycle")]
    public float fullCycleDuration = 120f;

    [Tooltip("Speed of transition between skyboxes")]
    public float transitionSpeed = 0.5f;

    [Header("Lighting")]
    public Light directionalLight;    // Assign Sun/Moon light

    [Header("Extra Night Light")]
    public Light nightExtraLight;     // Assign in Inspector (helps visibility during night)
    public float nightLightMaxIntensity = 1f; // How bright the extra light gets at night

    [Header("Fade Settings")]
    public RawImage fadeOutRawImage;  // Fullscreen UI RawImage for fade
    public float fadeDuration = 0.5f; // Duration of fade in/out

    private bool isDay = true;
    private int currentIndex = 0;
    private Material currentSkybox;
    private Material nextSkybox;
    private float timePerSkybox;
    private bool isTransitioning = false;

    void Start()
    {
        if (daySkyboxes.Length == 0 || nightSkyboxes.Length == 0)
        {
            Debug.LogError("Please assign both day and night skyboxes!");
            return;
        }

        // Start with first day skybox
        currentSkybox = daySkyboxes[0];
        RenderSettings.skybox = currentSkybox;
        DynamicGI.UpdateEnvironment();

        // Calculate time per phase
        timePerSkybox = fullCycleDuration / (daySkyboxes.Length + nightSkyboxes.Length);

        // Ensure night light starts off
        if (nightExtraLight != null)
            nightExtraLight.enabled = false;

        // Begin cycle
        StartCoroutine(CycleRoutine());
    }

    IEnumerator CycleRoutine()
    {
        while (true)
        {
            if (!isTransitioning)
            {
                yield return new WaitForSeconds(timePerSkybox);
                StartCoroutine(TransitionToNextSkybox());
            }
            yield return null;
        }
    }

    IEnumerator TransitionToNextSkybox()
    {
        isTransitioning = true;

        // Select next skybox
        if (isDay)
        {
            currentIndex++;
            if (currentIndex >= daySkyboxes.Length)
            {
                // Switch to night
                isDay = false;
                currentIndex = 0;
                nextSkybox = nightSkyboxes[currentIndex];
            }
            else
            {
                nextSkybox = daySkyboxes[currentIndex];
            }
        }
        else
        {
            currentIndex++;
            if (currentIndex >= nightSkyboxes.Length)
            {
                // Switch back to day
                isDay = true;
                currentIndex = 0;
                nextSkybox = daySkyboxes[currentIndex];
            }
            else
            {
                nextSkybox = nightSkyboxes[currentIndex];
            }
        }

        // Fade In
        if (fadeOutRawImage != null)
            yield return StartCoroutine(Fade(0f, 1f, fadeDuration));

        // Lerp between skyboxes
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime * transitionSpeed;
            RenderSettings.skybox.Lerp(currentSkybox, nextSkybox, t);
            DynamicGI.UpdateEnvironment();

            // Smooth light transition
            if (directionalLight != null)
            {
                float targetIntensity = isDay ? 1f : 0.05f;
                Color targetColor = isDay
                    ? new Color(1f, 0.95f, 0.8f)
                    : new Color(0.35f, 0.45f, 0.6f);

                directionalLight.intensity = Mathf.Lerp(directionalLight.intensity, targetIntensity, Time.deltaTime * 1.5f);
                directionalLight.color = Color.Lerp(directionalLight.color, targetColor, Time.deltaTime * 1.5f);
                directionalLight.transform.Rotate(Vector3.right, Time.deltaTime * 5f);
            }

            // Smooth fade for extra night light
            if (nightExtraLight != null)
            {
                if (!nightExtraLight.enabled)
                    nightExtraLight.enabled = true;

                float targetNightIntensity = isDay ? 0f : nightLightMaxIntensity;
                nightExtraLight.intensity = Mathf.Lerp(nightExtraLight.intensity, targetNightIntensity, Time.deltaTime * 2f);

                // If almost 0 intensity during day, disable to save performance
                if (isDay && nightExtraLight.intensity < 0.05f)
                    nightExtraLight.enabled = false;
            }

            yield return null;
        }

        // Finalize transition
        RenderSettings.skybox = nextSkybox;
        currentSkybox = nextSkybox;
        DynamicGI.UpdateEnvironment();

        // Fade Out
        if (fadeOutRawImage != null)
            yield return StartCoroutine(Fade(1f, 0f, fadeDuration));

        isTransitioning = false;
    }

    IEnumerator Fade(float startAlpha, float endAlpha, float duration)
    {
        if (fadeOutRawImage == null)
            yield break;

        float t = 0f;
        Color c = fadeOutRawImage.color;
        while (t < duration)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(startAlpha, endAlpha, t / duration);
            fadeOutRawImage.color = c;
            yield return null;
        }
        c.a = endAlpha;
        fadeOutRawImage.color = c;
    }
}
