using System.Collections.Generic;
using UnityEngine;

//This attribute makes it possible to create an ExperimentBuilder asset from Unity's "Assets → Create → Experiment → Config" menu
[CreateAssetMenu(fileName = "ExperimentConfig", menuName = "Experiment/Config")]

/// <summary>
/// Represents a block in the experiment, containing multiple trials.
/// Each block can have a unique configuration and set of trials.
/// Blocks are generated from the CSV data in the ExperimentBuilder.
/// The blockNumber is used to identify the block in the experiment.
/// The trials list contains all TrialConfig objects for this block.
/// </summary>
public class ExperimentBuilder : ScriptableObject   // A ScriptableObject that stores experiment configuration
{
    public TextAsset csvFile;         // Reference to the CSV file (dragged in from the Unity Inspector)
    public int numberOfTestBlocks = 1;    // How many blocks of trials to create (can be adjusted in Inspector)
    public float trialDuration = 15f;      // Trial duration in seconds
    public int trialMultiplier = 1; // How many times each trial is repeated in a block

    public List<BlockConfig> structure = new List<BlockConfig>(); // List to hold all generated blocks

    /// <summary>
    /// Generates the experiment structure based on the CSV data.
    /// It reads the CSV file, creates blocks, and populates them with trials.
    /// Each block contains trials that are configured based on the CSV data.
    /// The number of blocks can be set in the Builder, and each block will contain trials from the CSV.
    /// If no CSV file is assigned, it logs an error message.
    /// </summary>
    public void GenerateExperimentStructure()
    {
        if (csvFile == null)
        {
            Debug.LogError("No CSV assigned!");
            return;
        }

        var csvData = CSVReader.ReadCSV(csvFile);
        structure.Clear();

        for (int b = 0; b < numberOfTestBlocks + 1; b++) // Loop through the number of blocks (including practice block being the + 1)
        {
            BlockConfig block = new BlockConfig();
            block.blockNumber = b;
            block.trials = new List<TrialConfig>();

            for (int i = 0; i < csvData.Count; i++)
            {
                // Block 0 is practice → only "train" trials
                if (b == 0 && csvData[i]["trialType"].ToString() != "train")
                    continue;

                // For test blocks, only include "test" trials
                if (b > 0 && csvData[i]["trialType"].ToString() != "test")
                    continue;

                TrialConfig trial = new TrialConfig();
                trial.parameters = csvData[i];
                trial.trialID = trial.GetInt("trialID");
                trial.trialType = trial.GetString("trialType");
                block.trials.Add(trial);
            }

            // Duplicate trials according to multiplier
            if (b != 0 && trialMultiplier > 1) // Only for actual test blocks, not practice
            {
                List<TrialConfig> multipliedTrials = new List<TrialConfig>();
                foreach (var t in block.trials)
                {
                    for (int m = 0; m < trialMultiplier; m++)
                    {
                        TrialConfig copy = new TrialConfig();
                        copy.trialID = t.trialID; // keep original trial ID
                        copy.trialType = t.trialType;
                        copy.parameters = t.parameters;
                        multipliedTrials.Add(copy);
                    }
                }
                block.trials = multipliedTrials;
            }

            ShuffleTrials(block.trials);

            for (int i = 0; i < block.trials.Count; i++)
            {
                block.trials[i].trialNumber = i;
                block.trials[i].SyncInspectorParams();
            }

            structure.Add(block);
        }
    }

    /// <summary>
    /// Shuffles the trials in a block.
    /// This method randomly rearranges the order of trials in the provided list.
    /// It uses the Fisher-Yates shuffle algorithm to ensure a fair randomization.
    /// </summary>
    /// <param name="trials"></param>
    private void ShuffleTrials(List<TrialConfig> trials)
    {
        for (int i = 0; i < trials.Count; i++)
        {
            int rnd = Random.Range(i, trials.Count);
            var temp = trials[i];
            trials[i] = trials[rnd];
            trials[rnd] = temp;
        }
    }

}
