using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.InputSystem;

/// <summary>
/// Manages the experiment interaction and message system.
/// It initializes the UI, shows messages for the participant and listens for 
/// interactions from the controllers.
/// When there is a button press/interaction, it hides the UI panel.
/// </summary>
public class UIController : MonoBehaviour
{
    public GameObject panel;

    public InputActionReference continueActionSpacebar = null;
    public InputActionReference continueActionTrigger = null;
    public InputActionReference continueActionGrip = null;

    private TextMeshProUGUI uiText;
    private bool continuePressed = false;

    private void Awake()
    {
        if (panel != null)
            uiText = panel.transform.Find("TextHolder")?.GetComponent<TextMeshProUGUI>();

        EnableInputs();
    }

    /// <summary>
    /// Shows the UI panel when prompted, displays a pre-defined message and sets the 
    /// panel inactive after an action input/button press is received.
    /// </summary>
    /// <param name="message"></param>
    /// <param name="duration"></param>
    /// <param name="waitForAction"></param>
    /// <returns></returns>
    public IEnumerator ShowMessage(string message, float duration = 0f, bool waitForAction = false)
    {
        if (panel != null)
            panel.SetActive(true);

        if (uiText != null)
            uiText.text = message;

        if (waitForAction)
        {
            Time.timeScale = 1f;

            continuePressed = false;

            // Wait until no input is held
            yield return new WaitUntil(() => !continuePressed);

            // Wait for new input
            yield return new WaitUntil(() => continuePressed);

            // Wait for release again
            yield return new WaitUntil(() => !continuePressed);
        }
        else
        {
            yield return new WaitForSeconds(duration);
        }

        if (panel != null)
            panel.SetActive(false);
    }

        // ================== Action Input functions =================================
    
    private void OnEnable()
    {
        RegisterInputCallbacks();
    }

    private void OnDisable()
    {
        UnregisterInputCallbacks();
    }

    private void OnDestroy()
    {
        DisableInputs();
    }

    private void EnableInputs()
    {
        continueActionSpacebar?.action.Enable();
        continueActionTrigger?.action.Enable();
        continueActionGrip?.action.Enable();
    }

    private void DisableInputs()
    {
        continueActionSpacebar?.action.Disable();
        continueActionTrigger?.action.Disable();
        continueActionGrip?.action.Disable();
    }

    private void RegisterInputCallbacks()
    {
        if (continueActionSpacebar != null)
        {
            continueActionSpacebar.action.performed += OnButtonPressed;
            continueActionSpacebar.action.canceled += OnButtonReleased;
        }

        if (continueActionTrigger != null)
        {
            continueActionTrigger.action.performed += OnButtonPressed;
            continueActionTrigger.action.canceled += OnButtonReleased;
        }

        if (continueActionGrip != null)
        {
            continueActionGrip.action.performed += OnButtonPressed;
            continueActionGrip.action.canceled += OnButtonReleased;
        }
    }

    private void UnregisterInputCallbacks()
    {
        if (continueActionSpacebar != null)
        {
            continueActionSpacebar.action.performed -= OnButtonPressed;
            continueActionSpacebar.action.canceled -= OnButtonReleased;
        }

        if (continueActionTrigger != null)
        {
            continueActionTrigger.action.performed -= OnButtonPressed;
            continueActionTrigger.action.canceled -= OnButtonReleased;
        }

        if (continueActionGrip != null)
        {
            continueActionGrip.action.performed -= OnButtonPressed;
            continueActionGrip.action.canceled -= OnButtonReleased;
        }
    }

    private void OnButtonPressed(InputAction.CallbackContext context)
    {
        continuePressed = true;
    }

    private void OnButtonReleased(InputAction.CallbackContext context)
    {
        continuePressed = false;
    }
}
