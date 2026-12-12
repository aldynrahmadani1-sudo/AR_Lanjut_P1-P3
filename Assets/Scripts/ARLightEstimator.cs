using UnityEngine;
using UnityEngine.XR.ARFoundation;

[RequireComponent(typeof(Light))]
public class ARLightEstimator : MonoBehaviour
{
    [Header("Referensi AR Camera Manager")]
    [Tooltip("Tarik Main Camera AR di bawah XR Origin ke kolom ini")]
    public ARCameraManager arCameraManager;

    private Light _directionalLight;

    void Awake()
    {
        _directionalLight = GetComponent<Light>();
    }

    void OnEnable()
    {
        if (arCameraManager != null)
        {
            arCameraManager.frameReceived += OnCameraFrameReceived;
        }
    }

    void OnDisable()
    {
        if (arCameraManager != null)
        {
            arCameraManager.frameReceived -= OnCameraFrameReceived;
        }
    }

    private void OnCameraFrameReceived(ARCameraFrameEventArgs args)
    {
        if (args.lightEstimation.averageBrightness.HasValue)
        {
            _directionalLight.intensity = args.lightEstimation.averageBrightness.Value;
        }

        if (args.lightEstimation.averageColorTemperature.HasValue)
        {
            _directionalLight.colorTemperature = args.lightEstimation.averageColorTemperature.Value;
            _directionalLight.useColorTemperature = true;
        }

        if (args.lightEstimation.colorCorrection.HasValue)
        {
            _directionalLight.color = args.lightEstimation.colorCorrection.Value;
        }
    }
}