using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.IO;
using JetBrains.Annotations;
using System.Linq;

/// <summary>
/// The ExperimentHandler class manages the overall flow of the experiment, including initialization, 
/// block handling, and user interaction. Coroutines are used to handle asynchronous operations, 
/// such as waiting for user input and executing trials in a sequence.
/// </summary>
public class SampleExperimentHandler : MonoBehaviour
{
    public int ParticipantID;
    public string DataDir;
    public string ConditionsFile;
    public int FrameRate;

    public GameObject UI;
    public GameObject Lab;
    /*
     * !!! All variables prefixed with an underscore are part of the template and should only be used as intended !!!
     */

    [HideInInspector] public List<SampleBlockHandler> _blocks;
    [HideInInspector] public HashSet<string> _blockConditions;
    [HideInInspector] public int _currentBlockIndex;
    [HideInInspector] public TextMeshProUGUI _infoText;
    //this Type of the _logger has to be changed according to the device you use
    [HideInInspector] public SampleLogMain _logger;
    [HideInInspector] public Dictionary<int, Dictionary<string, string>> _trainTrialsConditions;
    [HideInInspector] public Dictionary<int, Dictionary<string, string>> _expTrialsConditions;
    


    /// <summary>
    /// Initialization method called at the start of the experiment.
    /// Sets the frame rate, initializes UI text and experiment blocks.
    /// </summary>
    void Start()
    {
        // Set refresh rates
        Application.targetFrameRate = FrameRate;

        //set the logger
        _logger = this.gameObject.GetComponent<SampleLogMain>();
        _logger.CreateDataDir(_logger.DataDir);
        _logger.CreateParticipantDirectory(ParticipantID);
        _logger.SetBlockID(1);
        _blockConditions = new HashSet<string>();

        //set and read conditions
        SetConditions(Application.dataPath + ConditionsFile + "SampleConditions.csv");
        ReadConditions(Application.dataPath + ConditionsFile + "SampleMyConditions.csv");
        
        
        // Initialize UI text and blocks
        _infoText = UI.transform.Find("TextHolder").gameObject.GetComponent<TextMeshProUGUI>();
        _blocks = InitializeBlocks();
        _currentBlockIndex = 0;
        // Start the experiment with a welcome message
        StartCoroutine(ShowMessageAndStartExperiment("Welcome to the experiment"));
    }

    /// <summary>
    /// Update method called once per frame.
    /// Checks the state of the current block and proceeds to the next one if completed.
    /// </summary>
    void Update()
    {
        //check if the blocks list is initialized correctly
        if (_blocks == null || _blocks.Count == 0 || _blocks[_currentBlockIndex] == null)
        {
            return;
        }

        // Proceed to the next block if the current one is complete
        if (_blocks[_currentBlockIndex].IsComplete)
        {
            _currentBlockIndex++;
            _logger.SetBlockID(_currentBlockIndex + 1);
            if (_currentBlockIndex < _blocks.Count)
            {
                StartCoroutine(ShowMessageAndStartExperiment("Well done!\n"
                    + "\n"
                    + "You can take a small pause now"
                    + "\n"
                    + "Press anything when you want to continue",_currentBlockIndex));
            }
            else
            {
                Debug.Log("Experiment complete!");
                Application.Quit();
            }
        }
    }
    /// <summary>
    /// Initializes the experiment blocks.
    /// </summary>
    /// <returns>List of initialized SampleBlockHandler objects.</returns>
    private List<SampleBlockHandler> InitializeBlocks()
    {
        List<SampleBlockHandler> result = new List<SampleBlockHandler>();
        foreach (string condition in _blockConditions)
        {
            result.Add(new SampleBlockHandler(this, condition));
        }
        return result;
    }
    /// <summary>
    /// we have a conditions file, that was created by someone else. It is not always structured as we need it.
    /// So we have this method to restructure it into a new .csv file that matches our desires
    /// </summary>
    /// <param name="filePath"></param> Where unprocessed conditions are
    private void SetConditions(string filePath)
    {
        string newfilePath = Application.dataPath + ConditionsFile + "SampleMyConditions.csv";
        string header = "cid,color,size";

        using (StreamWriter _dataWriter = new StreamWriter(newfilePath, false))
        {

            _dataWriter.WriteLine(header);
            var conditions = new Dictionary<int, Dictionary<string, string>>();

            using (var reader = new StreamReader(filePath))
            {
                // Read the header line first
                reader.ReadLine();

                List<string> color = new List<string>();
                List<string> size = new List<string>();

                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    string[] values = line.Split(',');
                    _blockConditions.Add(values[1]);
                    color.Add(values[2]);
                    size.Add(values[3]);
                    
                }

                int index = 1;
                while (color.Count > 0)
                {
                    string color_element = color[0];
                    color.RemoveAt(0);
                    int i = 0;
                    while (size.Count > i)
                    {
                        string size_element = size[i];
                        _dataWriter.WriteLine(index + "," + color_element + "," + size_element);
                        index++;
                        i++;
                    }
                }
            }

        }
    }

    /// <summary>
    /// Reads the conditions from the specified file and stores them in the appropriate dictionaries.
    /// </summary>
    /// <param name="filePath">The path to the conditions file.</param>
    private void ReadConditions(string filePath)
    {
        var conditions = new Dictionary<int, Dictionary<string, string>>();

        using (var reader = new StreamReader(filePath))
        {
            // Read the header line first
            string headerLine = reader.ReadLine();
            var headers = headerLine.Split(',');

            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                var values = line.Split(',');

                if (int.TryParse(values[0], out int id))
                {
                    var parameters = new Dictionary<string, string>();
                    for (int i = 1; i < headers.Length; i++)
                    {
                        parameters[headers[i]] = values[i];
                    }
                    conditions[id] = parameters;
                }
            }
        }

        _trainTrialsConditions = new Dictionary<int, Dictionary<string, string>>();
        _expTrialsConditions = new Dictionary<int, Dictionary<string, string>>();

        foreach (var condition in conditions)
        {
            if (condition.Key >= 100)
            {
                _trainTrialsConditions[condition.Key] = condition.Value;
            }
            else
            {
                _expTrialsConditions[condition.Key] = condition.Value;
            }
        }
    }

    /// <summary>
    /// Displays a message to the user and starts the experiment after the user presses the space key.
    /// Coroutines are used to handle asynchronous operations, allowing the program to wait for user input 
    /// or for certain conditions to be met without blocking the main thread.
    /// </summary>
    /// <param name="message">The message to display.</param>
    /// <param name="blockIndex">The index of the block to start (default is 0).</param>
    /// <returns>An IEnumerator for coroutine handling.</returns>
    private IEnumerator ShowMessageAndStartExperiment(string message, int blockIndex = 0)
    {
        _infoText.text = message;
        // wait for user to press 'Space'
        yield return new WaitUntil(() => Input.anyKeyDown);

        _infoText.text = "";
        yield return StartCoroutine(_blocks[blockIndex].EnterBlock());
    }
}
