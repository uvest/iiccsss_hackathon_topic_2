
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;
using System.Linq;
//using System.Runtime.Remoting.Messaging;

/// <summary>
/// Logger class for VR experiments, inheriting from the base Logger class..
/// </summary>
public class LogManager : LogInterface
{
    public string DataDir; // Path to the base directory for data

    protected string _participantDir; // Path to the directory for participant-specific data 
    protected string _dataFile; // Path to the data file
    protected string _participantID; // Participant ID
    protected string _blockID; // Block ID
    protected string _trialID; // Trial ID
    protected string _trialNumber; // Trial Number

    protected static StreamWriter _dataWriter; // StreamWriter for writing data

    // List of registered loggers
    public List<LogInterface> _loggerList;

    // -----------------------------------------------------------------------
    // API

    // <summary>
    // start the logging
    // </summary>
    public void StartLogging()
    {
        WriteHeader();
        IsMeasuring = true;
    }

    // <summary>
    // stop the logging
    // </summary>
    public void StopLogging()
    {
        IsMeasuring = false;
    }

    // <summary>
    // update the participant ID. Create participant folder if not existing.
    // </summary>
    public void SetParticipantID(string participantID)
    {
        _participantID = participantID;
        // create participant directory if not existing
        CreateParticipantDirectory(_participantID);
    }

    public void SetParticipantID(int participantID)
    {
        // Convert int to string and call the original method
        SetParticipantID(participantID.ToString());
    }


    // <summary>    
    // update the block ID.
    // </summary>
    public void SetBlockID(string blockID)
    {
        _blockID = blockID;
    }
    public void SetBlockID(int blockID)
    {
        SetBlockID(blockID.ToString());
    }


    // <summary>    
    // update the trial ID. Also update the DataFile accordingly
    // </summary>
    public void SetTrialID(string trialID)
    {
        _trialID = trialID;
        SetDataFile();
    }
    public void SetTrialID(int trialID)
    {
        SetTrialID(trialID.ToString());
    }


    /// <summary>
    ///  update the trial Number. Also update the DataFile accordingly
    /// </summary>
    /// <param name="trialNumber"></param>
        public void SetTrialNumber(string trialNumber)
    {
        _trialNumber = trialNumber;
        SetDataFile();
    }
    public void SetTrialNumber(int trialNumber)
    {
        SetTrialNumber(trialNumber.ToString());
    }


    /// <summary>
    /// Sets up the data file for a specific trial. in the format 
    /// "DataDir/pid_<pid>/bid_<bid>_tid_<tid>.csv"
    /// </summary>
    public void SetDataFile()
    {
        // Base filename without session number
        string baseFileName = $"part_{_participantID}_blockID_{_blockID}_trialNumber_{_trialNumber}.csv";
        string baseFilePath = Path.Combine(_participantDir, baseFileName);

        // Check if any files with this base pattern exist
        string[] existingFiles = Directory.GetFiles(_participantDir, $"part_{_participantID}_blockID_{_blockID}_trialNumber_{_trialNumber}*.csv");

        if (existingFiles.Length == 0)
        {
            // No pre-existing file yet: just save with the base filename
            _dataFile = baseFilePath;
        }
        else
        {
            // Files exist, so find max session number and increment

            int maxSession = 0;

            foreach (var file in existingFiles)
            {
                string fileName = Path.GetFileNameWithoutExtension(file); // e.g. "part_01_blockID_02_trialNumber_03_session_4"
                string[] parts = fileName.Split('_');

                int sessionIndex = Array.IndexOf(parts, "session");
                if (sessionIndex >= 0 && sessionIndex + 1 < parts.Length)
                {
                    if (int.TryParse(parts[sessionIndex + 1], out int sessionNum))
                    {
                        if (sessionNum > maxSession) maxSession = sessionNum;
                    }
                }
                else
                {
                    // If a file exists without "session", treat it as session 0
                    if (maxSession < 0) maxSession = 0;
                }
            }

            int newSessionNumber = maxSession + 1;

            _dataFile = Path.Combine(_participantDir,
                $"part_{_participantID}_blockID_{_blockID}_trialNumber_{_trialNumber}_session_{newSessionNumber}.csv");
        }
    }


    // End API
    // -----------------------------------------------------------------------



    /// <summary>
    /// Initializes all registered loggers
    /// </summary>
    void Start()
    {
        base.Initialize();
        //getting all the loggers attached to the ExperimentManager gameobject
        LogInterface[] components = gameObject.GetComponents<LogInterface>();
        foreach (LogInterface log in components)
        {
            if (this != log && log.enabled)
            {
                _loggerList.Add(log);
            }
        }
    }

    /// <summary>
    /// If logging, call each registered logger in turn
    /// </summary>
    void LateUpdate()
    {
        if (IsMeasuring)
        {
            Write(_dataFile, FormatData());
        }
    }

    /// <summary>
    /// Calls the FormatData method of each registered logger in turn 
    /// and concatenates their returned strings.
    /// </summary>
    /// <returns>A formatted data string.</returns>
    internal override string FormatData()
    {
        DateTime localDate = System.DateTime.Now;
        string timestamp = localDate.ToString("MM/dd/yy H:mm:ss.fff");

        string dataString = _participantID + "," +  _blockID + "," + _trialID + "," + _trialNumber + "," + timestamp;

        foreach (LogInterface mine in _loggerList)
        {
            dataString += "," + mine.FormatData();
        }
        return dataString;
    }

    internal override string FormatHeader()
    {
        string result = "participant_id,block_id,trial_id,trial_number, timestamp";
        return result;
    }

    // -----------------------------------------------------------------------
    // LogManager specific methods

    /// <summary>
    /// Writes the header line by calling each registered logger's FormatHeader method and concatenating the results.
    /// </summary>
    protected void WriteHeader()
    {
        string header = FormatHeader();

        foreach (LogInterface mine in _loggerList)
        {
            header += "," + mine.FormatHeader();
        }
        Write(_dataFile, header);
    }

    /// <summary>
    /// Creates the root data dir if it does not exist.
    /// </summary>
    /// <param name="dataDir">The base directory for data.</param>
    internal void CreateDataDir(string dataDir)
    {
        // Application.dataPath contains the path to the game folder, in this case and defaultly to the folder "Assets"
        // if there is a build of the game, then it will point to the build folder
        DataDir = Application.dataPath + dataDir; 
        if (!Directory.Exists(DataDir))
        {
            Directory.CreateDirectory(DataDir);
        }
    }

    /// <summary>
    /// Creates the directory for the participant's data if it does not exist and stores the path in _participantDir
    /// </summary>
    /// <param name="pid">The participant ID.</param>
    public void CreateParticipantDirectory(string pid)
    {
        _participantDir = DataDir + "part_" + pid + "/";
        if (!Directory.Exists(_participantDir))
        {
            Directory.CreateDirectory(_participantDir);
        }
    }
    public void CreateParticipantDirectory(int pid)
    {
        _participantDir = DataDir + "part_" + pid + "/";
        if (!Directory.Exists(_participantDir))
        {
            Directory.CreateDirectory(_participantDir);
        }
    }
    /// <summary>
    /// Writes content to the specified file.
    /// </summary>
    /// <param name="fileName">The name of the file.</param>
    /// <param name="content">The content to write.</param>
    protected void Write(string fileName, string content)
    {
        using (_dataWriter = new StreamWriter(fileName, true))
        {
            _dataWriter.WriteLine(content);
        }
    }
}

