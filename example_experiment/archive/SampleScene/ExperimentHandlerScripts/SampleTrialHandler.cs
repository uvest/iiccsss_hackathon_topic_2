using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro.EditorUtilities;
using UnityEngine;

/// <summary>
/// The SampleTrialHandler class manages an individual trial within an experiment.
/// It initializes the trial parameters, executes the trial logic, and handles user interaction during the trial.
/// </summary>
public class SampleTrialHandler
{
    /// <summary>
    /// Reference to the SampleExperimentHandler that owns this trial.
    /// </summary>
    public SampleExperimentHandler exp;
    public string Description { get; private set; }

    private GameObject cube;
    private Dictionary<string, string> _trialParameters;
    private int _trialIndex;  // Index of the trial in the sequence
    private int _sessionID;   // Unique ID for the session/conditions combination
    private bool _isComplete;  // Flag to indicate if the trial is complete

    /// <summary>
    /// Initializes a new instance of the SampleTrialHandler class.
    /// </summary>
    /// <param name="trialParameters">The parameters for the trial.</param>
    /// <param name="experimentHandler">The experiment handler that owns this trial.</param>
    /// <param name="description">A description of this trial.</param>
    /// <param name="trialIndex">The index of the trial in the sequence.</param>
    /// <param name="sessionID">The unique ID for the session/conditions combination.</param>
    public SampleTrialHandler(Dictionary<string, string> trialParameters,
                        SampleExperimentHandler experimentHandler,
                        string description,
                        int trialIndex,
                        int sessionID)
    {
        _trialParameters = trialParameters;
        exp = experimentHandler;
        Description = description;
        _trialIndex = trialIndex;
        _sessionID = sessionID;
        _isComplete = false;
        cube = exp.Lab.transform.Find("Cube").gameObject;
    }

    /// <summary>
    /// Executes the trial. This method contains the logic for running the trial,
    /// including waiting for user input to proceed.
    /// </summary>
    /// <returns>An IEnumerator for coroutine handling.</returns>
    public IEnumerator ExecuteTrial()
    {
        Debug.Log("Starting trial: " + Description + " Index: " + _trialIndex);
        exp._logger.SetDataFile();
        showMessage();
        yield return new WaitForSeconds(1);
        yield return new WaitUntil(() => Input.anyKeyDown);
        exp._infoText.text = "";
        exp._logger.StartLogging();
        // Logic of the experiment

        
        if (float.TryParse(_trialParameters["size"],System.Globalization.NumberStyles.Any, CultureInfo.InvariantCulture, out float size))
        {
            cube.transform.localScale = new Vector3(size, size, size);
        }

        MeshRenderer mr = (MeshRenderer) cube.GetComponent("MeshRenderer");
        Color newColor = mr.material.color; 
        switch (_trialParameters["color"].ToLower())
        {
            case "red":
                newColor = Color.red;
                break;
            case "blue":
                newColor = Color.blue;
                break;
            case "green":
                newColor = Color.green;
                break;
            case "yellow":
                newColor = Color.yellow;
                break;
            default:
                Debug.LogError("Color not identified: " + _trialParameters["color"]);
                break;
        }
        mr.material.color = newColor;
        yield return new WaitForSeconds(1);
        // Mark trial as complete
        _isComplete = true;

        // Awaiting until user presses Space button
        yield return new WaitUntil(() => _isComplete && Input.anyKeyDown);
        exp._logger.StopLogging();
        Debug.Log("Trial complete: " + Description);
    }

    /// <summary>
    /// Displays a message to the user. This method should be implemented to show
    /// specific instructions or information related to the trial.
    /// </summary>
    public void showMessage()
    {
        exp._infoText.text = Description + " " + _trialIndex + "\n\n";
        exp._infoText.text += "(in VR) As soon as this trial starts look around and observe your surroundings\n\n"
            + "(Laptop) Try to follow the cube with the cursor";
    }
}

