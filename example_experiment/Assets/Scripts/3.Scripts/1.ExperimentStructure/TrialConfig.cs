using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// Helper to be able to display the trial components in 
/// the ExperimentCOnfig Inspector, as Unity does not support Dictionary Serialiazable fields.
/// </summary>
[System.Serializable]
public class KeyValue
{
    public string key;
    public string value;
}


/// <summary>
/// Represents a trial in the experiment.
/// Each trial has a unique ID, type, and parameters.
/// The trialID is used to identify the trial in the CSV data.
/// </summary>
[System.Serializable]
public class TrialConfig
{
    [HideInInspector]
    public int trialID;          // Unique trisl parameter combination identifier from CSV
    [HideInInspector]
    public int trialNumber;      // Order in the block (after shuffling)
    [HideInInspector]
    public string trialType;
    public Dictionary<string, object> parameters = new Dictionary<string, object>();

    [SerializeField]
    public List<KeyValue> trialParameters = new List<KeyValue>();

    /// <summary>
    /// Retrieves a parameter value by key, with optional default value.
    /// If the key does not exist, returns the default value.
    /// If the value is not of the expected type, attempts to convert it.
    /// Supports int, float, and string types.
    /// </summary>
    /// <param name="key"></param>
    /// <param name="defaultValue"></param>
    /// <returns></returns>
    public int GetInt(string key, int defaultValue = 0)
    {
        if (!parameters.ContainsKey(key)) return defaultValue;
        if (parameters[key] is int i) return i;
        if (int.TryParse(parameters[key].ToString(), out int result)) return result;
        return defaultValue;
    }

    /// <summary>
    /// Retrieves a float parameter value by key, with optional default value.
    /// If the key does not exist, returns the default value.
    /// If the value is not of the expected type, attempts to convert it.
    /// Supports float and double types.
    /// </summary>
    /// <param name="key"></param>
    /// <param name="defaultValue"></param>
    /// <returns></returns>
    public float GetFloat(string key, float defaultValue = 0f)
    {
        if (!parameters.ContainsKey(key)) return defaultValue;
        if (parameters[key] is float f) return f;
        if (parameters[key] is double d) return (float)d;
        if (float.TryParse(parameters[key].ToString(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float result)) return result;
        return defaultValue;
    }

    /// <summary>
    /// Retrieves a string parameter value by key, with optional default value.
    /// If the key does not exist, returns the default value.
    /// If the value is not of the expected type, returns it as a string.
    /// Supports any object type by converting it to string.
    /// </summary>
    /// <param name="key"></param>
    /// <param name="defaultValue"></param>
    /// <returns></returns>
    public string GetString(string key, string defaultValue = "")
    {
        if (!parameters.ContainsKey(key)) return defaultValue;
        return parameters[key].ToString();
    }


    /// <summary>
    /// Sync the dictionary to the serializable list for Inspector viewing.
    /// </summary>
    public void SyncInspectorParams()
    {
        trialParameters.Clear();
        foreach (var kvp in parameters)
        {
            trialParameters.Add(new KeyValue { key = kvp.Key, value = kvp.Value.ToString() });
        }
    }
}
