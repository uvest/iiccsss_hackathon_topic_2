using System;
using System.Collections;
using System.Collections.Generic;
//using TreeEditor;
using UnityEngine;
using UnityEngine.XR;

/// <summary>
/// A logger class for recording eye-tracking data during VR experiments.
/// Inherits from LogInterface and logs gaze position and rotation data.
/// </summary>
public class LogEyetracking : LogInterface
{
    // The VR device used for eye tracking.
    private InputDevice eyeTrackingDevice;

    // The gaze position (x, y, z) of the user.
    public GameObject Lab;
    public GameObject XRRig;
    public GameObject[] worldObjects;

    private Vector3 gazePosition;
    private bool isTracking;
    private bool[] isFocusedOn;
    private int lastHitObject;
 
    // The gaze rotation (quaternion) of the user.
    private Quaternion gazeRotation;

    // Defines the input feature for gaze position.
    private static readonly InputFeatureUsage<Vector3> gazePositionFeature = new InputFeatureUsage<Vector3>("gazePosition");

    // Defines the input feature for gaze rotation.
    private static readonly InputFeatureUsage<Quaternion> gazeRotationFeature = new InputFeatureUsage<Quaternion>("gazeRotation");

    /// <summary>
    /// Unity's Start method. Initializes the logger and the eye-tracking device.
    /// </summary>
    void Start()
    {
        base.Initialize();
        isTracking = false;
        isFocusedOn = new bool[worldObjects.Length];
        InitializeEyeTrackingDevice();

        //checking if the eye tracking device is found
        if (!eyeTrackingDevice.isValid)
        {
            InitializeEyeTrackingDevice();
            if (!eyeTrackingDevice.isValid)
            {
                Debug.LogWarning("Eye tracking device not found.");
                return;
            }
        }
        else
        { 
            Debug.Log("Eye tracking device found: " + eyeTrackingDevice.name);
        }
    }

    /// <summary>
    /// Unity's Update method. Reads eye-tracking data and writes it to a log file if tracking is active.
    /// </summary>
    void Update()
    {
        // Get gaze data
        eyeTrackingDevice.TryGetFeatureValue(CommonUsages.isTracked, out bool enabled);
        isTracking = enabled;
        eyeTrackingDevice.TryGetFeatureValue(gazePositionFeature, out gazePosition);
        eyeTrackingDevice.TryGetFeatureValue(gazeRotationFeature, out gazeRotation);

        if (isTracking)
        {
            Vector3 gazeDirection = gazeRotation * Vector3.forward;
            Ray gazeRay = new Ray(gazePosition, gazeDirection);

            // Perform a raycast to detect the object being looked at
            if (Physics.Raycast(gazeRay, out RaycastHit hit))
            {
                // Check which object is hit
                for( int i = 0; i <= worldObjects.Length; i++)
                {
                    if (hit.collider.gameObject == worldObjects[i])
                    {
                        lastHitObject = i;
                        isFocusedOn[i] = true;
                        break;
                    }
                }
            } else
            {
                isFocusedOn[lastHitObject] = false;
            }
        }
    }

    
    /// <summary>
    /// Formats the eye-tracking data into a CSV-compatible string.
    /// </summary>
    /// <returns>A string containing the formatted data.</returns>
    internal override string FormatData()
    {
        string dataString;
        if (isTracking)
        {
            dataString = gazePosition.x + ","
                + gazePosition.y + ","
                + gazePosition.z + ","
                + gazeRotation.eulerAngles.x + ","
                + gazeRotation.eulerAngles.y + ","
                + gazeRotation.eulerAngles.z + ","
                + isFocusedOn[0] + ","
                + isFocusedOn[1] + ","
                + isFocusedOn[2];
        } else
        {
            dataString = null + ","
            + null + ","
            + null + ","
            + null + ","
            + null + ","
            + null + ",false,false,false";
        }
        return dataString;
    }

    /// <summary>
    /// Writes the header line for the log file.
    /// </summary>
    internal override string FormatHeader()
    {
        string header = "pid,sid,time,pos_x,pos_y,pos_z,rot_x,rot_y,rot_z,cube,con1,con2";
        return header;
    }

    /// <summary>
    /// Initializes the eye-tracking device by searching for devices with the EyeTracking characteristic.
    /// </summary>
    private void InitializeEyeTrackingDevice()
    {
        // Create a list to store all input devices that have the specified characteristics.
        List<InputDevice> inputDeviceList = new List<InputDevice>();

        // Populate the list with devices that have the "EyeTracking" characteristic.
        // This searches all connected input devices and filters them based on the characteristic.
        InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.EyeTracking, inputDeviceList);

        // Check if the list contains any devices.
        if (inputDeviceList.Count > 0)
        {
            // If there is at least one device in the list, select the first one as the eye-tracking device.
            eyeTrackingDevice = inputDeviceList[0];
        }
        // If no devices with the EyeTracking characteristic are found, the method silently exits,
        // leaving the `eyeTrackingDevice` uninitialized.
    }

}

