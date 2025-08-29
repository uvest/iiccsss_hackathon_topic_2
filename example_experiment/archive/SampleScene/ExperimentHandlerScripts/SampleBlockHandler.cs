using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The BlockHandler class manages a block of trials within an experiment.
/// It initializes the trials, manages their execution, and tracks the completion state of the block.
/// </summary>
public class SampleBlockHandler
{
    // Reference to the SampleExperimentHandler that owns this block
    private SampleExperimentHandler _experimentHandler;

    // List of trials in this block
    private List<SampleTrialHandler> _trials;
    private int _currentTrialIndex;

    /// <summary>
    /// Gets a value indicating whether this block is complete.
    /// </summary>
    public bool IsComplete { get; private set; }

    /// <summary>
    /// Gets the description of this block.
    /// </summary>
    public string Description { get; private set; }


    /// <summary>
    /// Initializes a new instance of the BlockHandler class.
    /// </summary>
    /// <param name="experimentHandler">The experiment handler that owns this block.</param>
    /// <param name="description">A description of this block.</param>
    public SampleBlockHandler(SampleExperimentHandler experimentHandler, string description)
    {
        _experimentHandler = experimentHandler;
        Description = description;
        _trials = InitializeTrials();
        _currentTrialIndex = 0;
        IsComplete = false;
    }

    /// <summary>
    /// Starts the execution of this block. Waits for user input to proceed through the trials.
    /// </summary>
    /// <returns>An IEnumerator for coroutine handling.</returns>
    public IEnumerator EnterBlock()
    {
        Debug.Log("Starting block: " + Description);
        _experimentHandler._infoText.text = "We are entering the block with cube speed: " + Description;
        CubeMovement script = (CubeMovement) _experimentHandler.Lab.transform.Find("Cube").gameObject.GetComponent("CubeMovement");
        if (float.TryParse(Description, out float speed))
        {
            script.Speed = speed;
        }
        yield return new WaitForSeconds(1);
        // Wait for the user to press the space key
        yield return new WaitUntil(() => Input.anyKeyDown);
        _experimentHandler._infoText.text = "";
        while (_currentTrialIndex < _trials.Count)
        {
            _experimentHandler._logger.SetTrialID(_currentTrialIndex+1);
            yield return _trials[_currentTrialIndex].ExecuteTrial();
            _currentTrialIndex++;
        }

        IsComplete = true;
    }

    /// <summary>
    /// Initializes the trials for this block.
    /// </summary>
    /// <returns>A list of initialized SampleTrialHandler objects.</returns>
    private List<SampleTrialHandler> InitializeTrials()
    {
        List<SampleTrialHandler> result = new List<SampleTrialHandler>();
        int trialIndex = 1;  // Counter for trial index

        // Initialize training trials
        if (_experimentHandler._trainTrialsConditions == null 
            && _experimentHandler._expTrialsConditions == null) return result;

        foreach (var trial in _experimentHandler._trainTrialsConditions)
        {
            SampleTrialHandler temp = new SampleTrialHandler(trial.Value, _experimentHandler, "Training Trial", trialIndex, trial.Key);
            result.Add(temp);
            trialIndex++;
        }

        // Initialize experimental trials
        foreach (var trial in _experimentHandler._expTrialsConditions)
        {
            SampleTrialHandler temp = new SampleTrialHandler(trial.Value, _experimentHandler, "Trial", trialIndex, trial.Key);
            result.Add(temp);
            trialIndex++;
        }

        return result;
    }
}



