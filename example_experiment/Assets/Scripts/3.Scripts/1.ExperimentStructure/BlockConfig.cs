using System.Collections.Generic;

/// <summary>
/// Represents a block in the experiment, containing multiple trials.
/// Each block can have a unique configuration and set of trials.
/// Blocks are generated from the CSV data in the ExperimentInspector.
/// The blockNumber is used to identify the block in the experiment.
/// The trials list contains all TrialConfig objects for this block.
/// </summary>
[System.Serializable]
public class BlockConfig
{
    public int blockNumber;
    public List<TrialConfig> trials = new List<TrialConfig>();
}
