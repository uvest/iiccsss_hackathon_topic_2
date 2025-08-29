
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;

/// <summary>
/// Logger class for VR experiments, inheriting from the base Logger class.
/// </summary>
public class SampleLogMain : SampleMyUniversalLogger
{
    public string DataDir; // Path to the base directory for data

    protected string _participantDir; // Path to the directory for participant-specific data 
    protected string _dataFile; // Path to the data file
    protected string _pid; // Participant ID
    protected string _cid; // Condition ID
    protected string _bid; // Block ID
    protected string _tid; // Trial ID

    protected static StreamWriter _dataWriter; // StreamWriter for writing data

    // List of registered loggers
    public List<SampleMyUniversalLogger> _loggerList;

    // -----------------------------------------------------------------------
    // API

    // <summary>
    // start the logging
    // </summary>
    public void StartLogging()
    {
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
        this._pid = participantID;
        // create participant directory if not existing
        this.CreateParticipantDirectory(this._pid);
    }

    public void SetParticipantID(int participantID)
    {
        // Convert int to string and call the original method
        SetParticipantID(participantID.ToString());
    }

    // <summary>
    // update the condition ID.
    // </summary>
    public void SetConditionID(string conditionID )
    {
        this._cid = conditionID;
    }
    public void SetConditionID(int conditionID)
    {
        SetConditionID(conditionID.ToString());
    }

    // <summary>    
    // update the block ID.
    // </summary>
    public void SetBlockID(string blockID)
    {
        this._bid = blockID;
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
        this._tid = trialID;
        this.SetDataFile();
    }
    public void SetTrialID(int trialID)
    {
        SetTrialID(trialID.ToString());
    }


    /// <summary>
    /// Sets up the data file for a specific trial. in the format 
    /// "DataDir/pid_<pid>/bid_<bid>_tid_<tid>.csv"
    /// </summary>
    public virtual void SetDataFile()
    {
        this._dataFile = this._participantDir +  "bid_" + this._bid + "_tid_" + this._tid + ".csv";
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
        SampleMyUniversalLogger[] components = this.gameObject.GetComponents<SampleMyUniversalLogger>();
        foreach (SampleMyUniversalLogger log in components)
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

        string dataString = _pid + ","
            + _cid + ","
            + timestamp + ",";

        foreach (SampleMyUniversalLogger mine in _loggerList)
        {
            dataString += "," + mine.FormatData();
        }
        return dataString;
    }

    internal override string FormatHeader()
    {
        string result = "pid,sid,time";
        return result;
    }

    // -----------------------------------------------------------------------
    // SampleLogMain specific methods

    /// <summary>
    /// Writes the header line by calling each registered logger's FormatHeader method and concatenating the results.
    /// </summary>
    protected void WriteHeader()
    {
        string header = this.FormatHeader();

        foreach (SampleMyUniversalLogger mine in _loggerList)
        {
            header += "," + mine.FormatHeader();
        }
        Write(this._dataFile, header);
    }

    /// <summary>
    /// Creates the root data dir if it does not exist.
    /// </summary>
    /// <param name="dataDir">The base directory for data.</param>
    internal void CreateDataDir(string dataDir)
    {
        // Application.dataPath contains the path to the game folder, in this case and defaultly to the folder "Assets"
        // if there is a build of the game, then it will point to the build folder
        this.DataDir = Application.dataPath + dataDir; 
        if (!Directory.Exists(this.DataDir))
        {
            Directory.CreateDirectory(this.DataDir);
        }
    }

    /// <summary>
    /// Creates the directory for the participant's data if it does not exist and stores the path in this._participantDir
    /// </summary>
    /// <param name="pid">The participant ID.</param>
    public void CreateParticipantDirectory(string pid)
    {
        this._participantDir = DataDir + "part_" + pid + "/";
        if (!Directory.Exists(_participantDir))
        {
            Directory.CreateDirectory(_participantDir);
        }
    }
    public void CreateParticipantDirectory(int pid)
    {
        this._participantDir = DataDir + "part_" + pid + "/";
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

