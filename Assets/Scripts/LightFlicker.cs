
using UnityEngine;

public class LightFlicker : MonoBehaviour
{
    [Header("Light")]
    [SerializeField] private Light pointLight;
    [SerializeField] private float maxIntensity = 2f;

    [Header("On / Off Flicker")]
    [SerializeField] private float minOnTime = 0.5f;
    [SerializeField] private float maxOnTime = 2f;
    [SerializeField] private float minOffTime = 0.1f;
    [SerializeField] private float maxOffTime = 0.3f;

    [Header("Intensity Fluctuations")]
    [Range(0f, 1f)]
    [SerializeField] private float fluctuationAmount = 0.6f;
    [SerializeField] private float fluctuationSpeed = 10f;

    [Header("Debug")]
    [SerializeField] private bool showDebug = true;

    private bool isLightOn = true;
    private float currentTime = 0f;
    private float nextSwitchTime;
    private float noiseSeed;

    void Start()
    {
        if (pointLight == null)
            pointLight = GetComponent<Light>();

        if (pointLight == null)
        {
            Debug.LogError("No Light assigned!", this);
            enabled = false;
            return;
        }

        noiseSeed = Random.Range(0f, 1000f);
        nextSwitchTime = Random.Range(minOnTime, maxOnTime);

        pointLight.intensity = maxIntensity;

        if (showDebug)
            Debug.Log("LightFlicker started: " + pointLight.name);
    }

    void Update()
    {
        currentTime += Time.deltaTime;

        // Check whether the light should switch states
        if (currentTime >= nextSwitchTime)
        {
            ToggleLight();
        }

        // Apply intensity fluctuations while on
        if (isLightOn)
        {
            float noise = Mathf.PerlinNoise(
                Time.time * fluctuationSpeed,
                noiseSeed
            );

            float minIntensity =
                maxIntensity * (1f - fluctuationAmount);

            pointLight.intensity = Mathf.Lerp(
                minIntensity,
                maxIntensity,
                noise
            );
        }
        else
        {
            pointLight.intensity = 0f;
        }
    }

    void ToggleLight()
    {
        isLightOn = !isLightOn;
        currentTime = 0f;

        if (isLightOn)
        {
            nextSwitchTime = Random.Range(
                minOnTime, maxOnTime
            );
        }
        else
        {
            nextSwitchTime = Random.Range(
                minOffTime, maxOffTime
            );
        }

        if (showDebug)
        {
            Debug.Log(
                pointLight.name +
                (isLightOn ? " ON" : " OFF")
            );
        }
    }
}
