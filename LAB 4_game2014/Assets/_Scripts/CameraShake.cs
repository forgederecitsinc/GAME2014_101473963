using Cinemachine;
using UnityEngine;

// Controls temporary camera shake through a Cinemachine virtual camera.
public class CameraShake : MonoBehaviour
{
    // Shared instance used by gameplay scripts to request a shake.
    public static CameraShake Instance;

    [Header("Shake Settings")]
    // Camera noise component and default shake strength and duration.
    public CinemachineVirtualCamera virtualCamera;
    public float shakeIntensity = 3f;
    public float shakeDuration = 0.25f;

    // Cached noise settings and the remaining time for the current shake.
    private CinemachineBasicMultiChannelPerlin perlin;
    private float shakeTimer;

    // Make this camera shake component available to other scripts.
    void Awake()
    {
        Instance = this;
    }

    // Find the virtual camera and start with its shake disabled.
    void Start()
    {
        if (virtualCamera == null)
        {
            virtualCamera = GetComponent<CinemachineVirtualCamera>();
        }

        if (virtualCamera != null)
        {
            perlin = virtualCamera.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
            if (perlin != null)
            {
                perlin.m_AmplitudeGain = 0f;
            }
        }
    }

    // Count down the shake and stop it when its duration expires.
    void Update()
    {
        if (shakeTimer > 0f)
        {
            shakeTimer -= Time.deltaTime;
            if (shakeTimer <= 0f && perlin != null)
            {
                perlin.m_AmplitudeGain = 0f;
            }
        }
    }

    // Start a shake using the configured default values.
    public void Shake()
    {
        Shake(shakeIntensity, shakeDuration);
    }

    // Set the camera shake strength and duration.
    public void Shake(float intensity, float duration)
    {
        if (perlin == null) return;

        perlin.m_AmplitudeGain = intensity;
        shakeTimer = duration;
    }
}
