using UnityEngine;
using Unity.XR;
using Unity.XR.CoreUtils;

/// <summary>
/// Controls the movement of a cube in the experiment.
/// The cube can move vertically or horizontally based on the configuration.
/// It resets its position at the start of each trial.
/// </summary>
public class TargetMovement : MonoBehaviour
{
    public enum MovementDirection { Vertical, Horizontal }

    [Header("General Settings")]
    public MovementDirection movementType = MovementDirection.Horizontal;
    public float speed = 1f; // m/sec

    [Header("Vertical Settings")]
    public float maxLift = 1.5f; // vertical limit

    [Header("Horizontal Settings")]
    public float range = 0.5f; // horizontal limit

    public Vector3 startPos;

    void Start()
    {
    }

    void Update()
    {
        if (!gameObject.activeSelf) return;

        if (movementType == MovementDirection.Vertical)
            MoveVertical();
        else
            MoveHorizontal();
    }

    /// <summary>
    /// Moves the cube vertically up and down relative to startPos.y.
    /// Keeps X and Z fixed.
    /// </summary>
    void MoveVertical()
    {
        float offset = Mathf.PingPong(Time.time * speed, maxLift);
        transform.position = new Vector3(startPos.x, startPos.y + offset, startPos.z);
    }

    /// <summary>
    /// Moves the cube horizontally left and right relative to startPos.x.
    /// Keeps Y and Z fixed.
    /// </summary>
    void MoveHorizontal()
    {
        float offset = Mathf.PingPong(Time.time * speed, range * 2) - range;
        transform.position = new Vector3(startPos.x + offset, startPos.y, startPos.z);
    }


    public void InitializeStartPosition()
    {
        if (Camera.main == null)
        {
            Debug.LogError("Main Camera is not assigned or missing!");
            return;
        }

        Vector3 cameraForward = Camera.main.transform.forward;
        cameraForward.y = 0; // Flatten on horizontal plane

        startPos = Camera.main.transform.position + cameraForward.normalized * 0.3f;
        startPos.y -= 0.4f;

        transform.position = startPos;
    }

    /// <summary>
    /// Resets the cube's position to its initial start position.
    /// This method is called at the start of each trial to ensure the cube is in the correct position.
    /// It sets the cube's position back to the initial start position defined in Start().
    /// </summary>
    public void ResetPosition()
    {
        transform.position = startPos;
    }
}
