using UnityEngine;

/// <summary>
/// Showcase component demonstrating the day/night timing and directional-light
/// rotation approach used by GameProcessor.
/// </summary>
public class DayNightCycle : MonoBehaviour
{
    [Header("Time")]
    [SerializeField] private float dayDuration = 600f;
    [SerializeField, Range(0f, 1f)] private float nightStartProgress = 0.75f;
    [SerializeField, Range(0f, 1f)] private float nightEndProgress = 0.25f;

    [Header("Light")]
    [SerializeField] private Light directionalLight;
    [SerializeField] private float minXRotation = 15f;
    [SerializeField] private float maxXRotation = 90f;
    [SerializeField] private float dayIntensity = 0.8f;
    [SerializeField] private float nightIntensity = 0f;
    [SerializeField] private float dayAmbientIntensity = 0.4f;
    [SerializeField] private float nightAmbientIntensity = 0f;

    private float currentTime;
    private bool isDayTime = true;

    private void Start()
    {
        currentTime = dayDuration * 0.375f; // Start at about 9:00.
        UpdateCycle();
    }

    private void Update()
    {
        if (dayDuration <= 0f)
            return;

        currentTime += Time.deltaTime;

        if (currentTime >= dayDuration)
            currentTime = 0f;

        UpdateCycle();
    }

    private void UpdateCycle()
    {
        float progress = currentTime / dayDuration;

        if (nightEndProgress < nightStartProgress)
            isDayTime = progress >= nightEndProgress && progress < nightStartProgress;
        else
            isDayTime = progress >= nightEndProgress || progress < nightStartProgress;

        ApplyLighting(progress);
    }

    private void ApplyLighting(float progress)
    {
        if (directionalLight == null)
            return;

        directionalLight.enabled = isDayTime;
        directionalLight.intensity = isDayTime ? dayIntensity : nightIntensity;

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientIntensity = isDayTime
            ? dayAmbientIntensity
            : nightAmbientIntensity;
        RenderSettings.ambientLight = isDayTime
            ? new Color(0.8f, 0.8f, 0.8f)
            : Color.black;

        if (isDayTime)
            UpdateLightRotation(progress);
    }

    private void UpdateLightRotation(float progress)
    {
        float dayProgress;

        if (nightEndProgress < nightStartProgress)
        {
            dayProgress = (progress - nightEndProgress) /
                         (nightStartProgress - nightEndProgress);
        }
        else if (progress >= nightEndProgress)
        {
            dayProgress = (progress - nightEndProgress) /
                         (1f - nightEndProgress + nightStartProgress);
        }
        else
        {
            dayProgress = (progress + 1f - nightEndProgress) /
                         (1f - nightEndProgress + nightStartProgress);
        }

        dayProgress = Mathf.Clamp01(dayProgress);

        float sineValue = Mathf.Sin(dayProgress * Mathf.PI);
        float xRotation = Mathf.Lerp(minXRotation, maxXRotation, sineValue);

        Vector3 rotation = directionalLight.transform.eulerAngles;
        directionalLight.transform.rotation =
            Quaternion.Euler(xRotation, rotation.y, rotation.z);
    }
}
