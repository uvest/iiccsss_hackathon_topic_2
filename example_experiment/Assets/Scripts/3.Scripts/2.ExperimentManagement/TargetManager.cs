using UnityEngine;
using System.Collections;

/// <summary>
/// Controls the cube's behavior during trials.
/// It manages the cube's activation state and resets its position at the start of each trial.
/// The cube can be activated or deactivated based on the trial state.
/// This script is attached to the cube GameObject in the scene.
/// It requires a TargetMovement component to reset the cube's position at the start of each trial.
/// </summary>
public class TargetManager : MonoBehaviour
{
    private TargetMovement targetMovement;
    private Renderer targetRenderer;

    /// <summary>
    /// Initializes the TargetManager.
    /// It retrieves the TargetMovement component and sets the cube to inactive initially.
    /// This ensures that the cube is not visible or interactive until a trial starts.
    /// The TargetMovement component is responsible for handling the cube's position and movement logic.
    /// </summary>
    void Awake()
    {
        targetMovement = GetComponent<TargetMovement>();
        targetRenderer = GetComponent<Renderer>();            
        gameObject.SetActive(false);
    }

    /// <summary>
    /// Runs a trial for a specified duration.
    /// This method activates the cube, resets its position, and waits for the specified duration.
    /// Additionally the method sets the cube's size, color and speed parameters that are stored in a 
    /// Trialconfig object and passed as a parameter trial.
    /// It is called during each trial to manage the cube's visibility and interaction state.
    /// The cube will be active for the duration of the trial, allowing participants to interact with it.
    /// After the duration, the cube will be deactivated automatically.
    /// </summary>
    /// <param name="duration"></param>
    /// <param name="trial"></param>
    /// <returns></returns>
    public IEnumerator MoveTarget(float duration, TrialConfig trial)
    {
        // Apply color
        string colorName = trial.GetString("color", "white");
        Color color;
        if (!ColorUtility.TryParseHtmlString(colorName, out color))
        {
            // Fallback to known colors
            switch (colorName.ToLower())
            {
                case "red": color = Color.red; break;
                case "blue": color = Color.blue; break;
                case "green": color = Color.green; break;
                case "yellow": color = Color.yellow; break;
                case "white": color = Color.white; break;
                default:
                    Debug.LogError("Invalid color: " + colorName);
                    color = Color.white;
                    break;
            }
        }
        targetRenderer.material.color = color;

        // Apply size
        float size = trial.GetFloat("size", 1f);
        transform.localScale = Vector3.one * size;

        // Apply speed
        targetMovement.speed = trial.GetFloat("speed", 1f);

        targetMovement?.InitializeStartPosition();
        targetMovement?.ResetPosition();
        gameObject.SetActive(true);
        
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }

        gameObject.SetActive(false);
    }

}
