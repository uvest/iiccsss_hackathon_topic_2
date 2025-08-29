using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO.Ports;

/// <summary>
/// Manages the experiment flow, including blocks and trials.
/// It initializes the UI and cube controllers, generates blocks from the CSV data,
/// and runs the experiment by iterating through blocks and trials.
/// </summary>
public class ExperimentManager : MonoBehaviour
{

    [Header("Object References")]
    public GameObject UI;    
    public GameObject Cube; 

    private UIController UIController;
    private TargetManager targetManager;

    [Header("Experiment Settings")]
    public ExperimentBuilder experimentConfig;
    public string participantID;

    [Header("Logger Reference")]
    public LogManager logger;
    private LogVRComponents vrLogger;
    private LogEyetracking eyetrackingLogger;


    // Private variables to manage blocks and trials
    private List<BlockConfig> experimentStructure = new List<BlockConfig>();
    private int currentBlockIndex = 0;
    private int currentTrialIndex = 0;

    /// <summary>
    /// Initializes the ExperimentManager.
    /// It retrieves the UIController and TargetManager components from the assigned GameObjects.
    /// If the controllers or experiment config are not found, it logs an error message.
    /// It generates blocks and trials from the CSV data in the ExperimentBuilder.
    /// Finally, it starts the experiment by calling RunExperiment coroutine.
    /// </summary>
    void Start()
    {
        // Check if all public variables are assigned

        if (UI != null)
            UIController = UI.GetComponent<UIController>();

        if (Cube != null)
            targetManager = Cube.GetComponent<TargetManager>();

        if (UIController == null || targetManager == null)
        {
            Debug.LogError("Controllers not found on assigned objects!");
            return;
        }

        if (experimentConfig == null)
        {
            Debug.LogError("Experiment config not assigned!");
            return;
        }

        if (logger == null)
        {
            Debug.LogError("Logger not assigned!");
            return;
        }


        // Generate blocks and trials from CSV
        experimentConfig.GenerateExperimentStructure();
        experimentStructure = experimentConfig.structure;

        // Set up logger's directory and participant ID
        logger.CreateDataDir("/data/");
        logger.SetParticipantID(participantID);
        
        // Get other loggers from the same GameObject as LogManager
        vrLogger = logger.GetComponent<LogVRComponents>();
        eyetrackingLogger = logger.GetComponent<LogEyetracking>();

        // STart the experiment
        StartCoroutine(RunExperiment());
    }

    /// <summary>
    ///  Runs the entire experiment.
    /// It iterates through each block and trial, displaying messages and running trials.
    /// The experiment flow includes showing start messages, block messages, and trial messages.
    /// After all trials are completed, it shows a completion message and exits the application.
    /// </summary>
    /// <returns></returns>
    IEnumerator RunExperiment()
    {
        // Step 1: Show start message
        yield return UIController.ShowMessage("Welcome! Press the controller's trigger, \nor handle button \nto continue.", waitForAction: true);

        // Iterate through each block
        while (currentBlockIndex < experimentStructure.Count)
        {
            // Retrieve current block and save blockNumber in logger
            BlockConfig block = experimentStructure[currentBlockIndex];
            logger.SetBlockID(block.blockNumber);

            // Step 2: Show block message
            string blockMessage = currentBlockIndex == 0
                ? $"Practice Block {block.blockNumber}\nThis is a practice. Press a button to continue."
                : $"Block {block.blockNumber}\nPress a button to continue.";

            yield return UIController.ShowMessage(blockMessage, waitForAction: true);

            currentTrialIndex = 0;

            // Iterate through each trial in the block
            while (currentTrialIndex < block.trials.Count)
            {
                // Get the current trial, save it components in the logger
                TrialConfig trial = block.trials[currentTrialIndex];
                logger.SetTrialID(trial.trialID);
                logger.SetTrialNumber(trial.trialNumber);
                vrLogger.cubeSize = trial.GetFloat("size");
                vrLogger.cubeSpeed = trial.GetFloat("speed");
                vrLogger.cubeColor = trial.GetString("color");
                logger.StartLogging();

                // Step 3a: Show trial message
                yield return UIController.ShowMessage($"Trial {trial.trialNumber}\nPress a button to start", waitForAction: true);

                // Step 3b: Run cube trial
                yield return targetManager.MoveTarget(experimentConfig.trialDuration, trial);

                // Stop logging
                logger.StopLogging();

                currentTrialIndex++;
            }

            currentBlockIndex++;
        }

        // Step 4: Experiment finished
        yield return UIController.ShowMessage("Experiment finished! Thank you!", waitForAction: true);

        // Step 5: Exit application
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false; // Stops play mode in editor
#else
        Application.Quit(); // Quits the built game
#endif
    }
}
