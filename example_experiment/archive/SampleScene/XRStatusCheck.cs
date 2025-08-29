using UnityEngine;
using UnityEngine.XR;

public class XRStatusCheck : MonoBehaviour
{
    void Start()
    {
        Debug.Log("XR enabled: " + XRSettings.enabled);
        Debug.Log("XR device: " + XRSettings.loadedDeviceName);
        Debug.Log("Stereo: " + XRSettings.stereoRenderingMode);
    }
}
