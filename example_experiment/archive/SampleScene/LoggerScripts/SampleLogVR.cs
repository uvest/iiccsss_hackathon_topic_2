using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;

/// <summary>
/// Logger class for VR experiments, inheriting from the base Logger class.
/// </summary>
public class SampleLogVR : SampleMyUniversalLogger
{
    public GameObject Lab;
    public GameObject Cube;
    public GameObject Controller1;
    public GameObject Controller2;
    private GameObject _cube;
    private GameObject _controller1;
    private GameObject _controller2;
    /// <summary>
    /// Initializes the VR logger.
    /// </summary>
    void Start()
    {
        base.Initialize();
        _cube = Cube;
        _controller1 = Controller1;
        _controller2 = Controller2;
    }

    void Update()
    {
    }

    /// <summary>
    /// Formats the data to be logged.
    /// </summary>
    /// <returns>A formatted data string.</returns>
    internal override string FormatData()
    {
        string dataString = _cube.transform.localPosition.x + ","
            + _cube.transform.localPosition.y + ","
            + _cube.transform.localPosition.z + ","
            + _cube.transform.localEulerAngles.x + ","
            + _cube.transform.localEulerAngles.y + ","
            + _cube.transform.localEulerAngles.z + ","
            + _controller1.transform.position + "," 
            + _controller2.transform.position;

        return dataString;
    }

    /// <summary>
    /// Writes the header line to the data file.
    /// </summary>
    internal override string FormatHeader()
    {
        string header = "pos_x,pos_y,pos_z,rot_x,rot_y,rot_z,c1_position,c2_position";
        return header;
    }
}

