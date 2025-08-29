using UnityEditor;
using UnityEngine;

// Specifies that this custom inspector is for the SampleExperimentHandler component
[CustomEditor(typeof(SampleExperimentHandler))]
public class SampleExperimentHandlerEditor : Editor
{
    // Variables to manage the foldout state of sections
    private bool showSettings = true;
    private bool showGameObjects = true;

    // Override the OnInspectorGUI method to create a custom inspector interface
    public override void OnInspectorGUI()
    {
        // Get a reference to the inspected object (SampleExperimentHandler)
        SampleExperimentHandler handler = (SampleExperimentHandler)target;

        // Display the main parameters
        handler.ParticipantID = EditorGUILayout.IntField("Participant ID", handler.ParticipantID);

        // Foldout section for GameObject fields
        showGameObjects = EditorGUILayout.Foldout(showGameObjects, "GameObjects");
        if (showGameObjects)
        {
            // Increase the indent level to visually indicate nesting
            EditorGUI.indentLevel++;

            // Display fields for setting GameObjects
            handler.UI = (GameObject)EditorGUILayout.ObjectField("UI", handler.UI, typeof(GameObject), true);
            handler.Lab = (GameObject)EditorGUILayout.ObjectField("Lab", handler.Lab, typeof(GameObject), true);

            // Decrease the indent level back to normal
            EditorGUI.indentLevel--;
        }

        // Foldout section for settings
        showSettings = EditorGUILayout.Foldout(showSettings, "Settings");
        if (showSettings)
        {
            EditorGUI.indentLevel++;

            handler.DataDir = EditorGUILayout.TextField("Data Directory", handler.DataDir);
            handler.ConditionsFile = EditorGUILayout.TextField("Conditions File", handler.ConditionsFile);
            handler.FrameRate = EditorGUILayout.IntField("Frame Rate", handler.FrameRate);

            EditorGUI.indentLevel--;
        }

        // Mark the object as dirty if any changes were made, so Unity saves the changes
        if (GUI.changed)
        {
            EditorUtility.SetDirty(target);
        }
    }
}