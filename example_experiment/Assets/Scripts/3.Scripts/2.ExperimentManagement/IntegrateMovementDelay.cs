using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// class to integrate a movement delay for a VR controller's representation
// this script can be attached to a GameObject (a child of the left or right controller instances under the OVRPlayerController)
// that should follow the VR controller in VR and simultaneously delay the position updates by a specified amount of time, given in [ms.]
public class IntegrateMovementDelay : MonoBehaviour
{
    [Tooltip("The transform to follow (your VR controller)")]
    public Transform target;

    [Tooltip("Delay in milliseconds, default 0 ms.")]
    public float delayMs = 0f;

    private Queue<TimeStampedPosition> positionHistory = new Queue<TimeStampedPosition>();
    private float delaySeconds;

    private struct TimeStampedPosition
    {
        public Vector3 position;
        public Quaternion rotation;
        public float time;
    }

    // Start is called before the first frame update
    void Start()
    {
        delaySeconds = delayMs / 1000f;
    }

    // Update is called once per frame
    void Update()
    {
        if (target == null) return;

        // Record the target's current position & rotation with timestamp
        TimeStampedPosition newRecord;
        newRecord.position = target.position;
        newRecord.rotation = target.rotation;
        newRecord.time = Time.time;
        positionHistory.Enqueue(newRecord);

        // Remove positions newer than our delay
        while (positionHistory.Count > 0 && (Time.time - positionHistory.Peek().time) > delaySeconds)
        {
            TimeStampedPosition oldRecord = positionHistory.Dequeue();
            transform.position = oldRecord.position;
            transform.rotation = oldRecord.rotation;
        }
    }
}

