using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;

/// <summary>
/// Abstract class for logging data from different devices.
/// </summary>
public abstract class SampleMyUniversalLogger : MonoBehaviour
{
    public bool IsMeasuring; // Flag to indicate if logging is active

    /// <summary>
    /// Initializes the logger. This method should be called in the derived class's Start method.
    /// </summary>
    protected virtual void Initialize()
    {
        IsMeasuring = false;
    }

    /// <summary>
    /// Formats the data to be logged. This method must be implemented in derived classes.
    /// </summary>
    /// <returns>A formatted data string.</returns>
    internal abstract string FormatData();

    /// <summary>
    /// Format the header line. This method must be implemented in derived classes.
    /// </summary>
    internal abstract string FormatHeader();

}
