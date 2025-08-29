using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;
using Unity.XR;
using Unity.XR.CoreUtils;


/// <summary>
/// Logger class for VR experiments, inheriting from the base Logger class.
/// </summary>
public class LogVRComponents : LogInterface
{
    public GameObject Lab;
    public GameObject Cube;
    public Camera XRRigCamera;
    public GameObject ControllerLeft;
    public GameObject ControllerRight;
    private GameObject _cube;
    private Camera _XRRigCamera;
    private GameObject _controllerLeft;
    private GameObject _controllerRight;

    [HideInInspector] public float cubeSize;
    [HideInInspector] public string cubeColor;
    [HideInInspector] public float cubeSpeed;

    /// <summary>
    /// Initializes the VR logger.
    /// </summary>
    void Start()
    {
        base.Initialize();
        _cube = Cube;
        _XRRigCamera = XRRigCamera;
        _controllerLeft = ControllerLeft;
        _controllerRight = ControllerRight;
    }

    void Update()
    {
        if (_cube == null || XRRigCamera == null || _controllerLeft == null || _controllerRight == null)
        {
            Debug.LogWarning("One or more VR components are not assigned!");
            return;
        }
    }

    /// <summary>
    /// Formats the data to be logged.
    /// </summary>
    /// <returns>A formatted data string.</returns>
    internal override string FormatData()
    {
        string dataString = 
            // cube parameters from conditions file
            cubeSize + "," + cubeColor + "," + cubeSpeed + "," +

            // cube position and rotation
            _cube.transform.position.x + "," + _cube.transform.position.y + "," + _cube.transform.position.z + "," +
            _cube.transform.eulerAngles.x + "," + _cube.transform.eulerAngles.y + "," + _cube.transform.eulerAngles.z + "," +

            // headset position and rotation
            _XRRigCamera.transform.position.x + "," + _XRRigCamera.transform.position.y + "," + _XRRigCamera.transform.position.z + "," + 
            _XRRigCamera.transform.eulerAngles.x + "," + _XRRigCamera.transform.eulerAngles.y + "," + _XRRigCamera.transform.eulerAngles.z + "," + 

            // controller left position and rotation
            _controllerLeft.transform.position.x + "," + _controllerLeft.transform.position.y + "," + _controllerLeft.transform.position.z + "," +
            _controllerLeft.transform.eulerAngles.x + "," + _controllerLeft.transform.eulerAngles.y + "," + _controllerLeft.transform.eulerAngles.z + "," +

            // controller right position and rotation
            _controllerRight.transform.position.x + "," + _controllerRight.transform.position.y + "," + _controllerRight.transform.position.z + "," +
            _controllerRight.transform.eulerAngles.x + "," + _controllerRight.transform.eulerAngles.y + "," + _controllerRight.transform.eulerAngles.z;

        return dataString;
    }

    /// <summary>
    /// Writes the header line to the data file.
    /// </summary>
    internal override string FormatHeader()
    {
        string header = "cube_size,cube_color,cube_speed," +
        "cube_pos_x,cube_pos_y,cube_pos_z,cube_rot_x,cube_rot_y,cube_rot_z," +
        "xr_pos_x,xr_pos_y,xr_pos_z,xr_rot_x,xr_rot_y,xr_rot_z," +
        "controllerLeft_pos_x,controllerLeft_pos_y,controllerLeft_pos_z,controllerLeft_rot_x,controllerLeft_rot_y,controllerLeft_rot_z," +
        "controllerRight_pos_x,controllerRight_pos_y,controllerRight_pos_z,controllerRight_rot_x,controllerRight_rot_y,controllerRight_rot_z";

        return header;
    }
}

