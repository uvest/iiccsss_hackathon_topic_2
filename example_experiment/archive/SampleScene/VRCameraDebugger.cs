using UnityEngine;

public class VRCameraDebugger : MonoBehaviour
{
    void OnPreCull()
    {
        if (Camera.current != null)
        {
            string eyeName = "[Unknown Eye]";
            if (Camera.current.stereoActiveEye == Camera.MonoOrStereoscopicEye.Left)
                eyeName = "Left Eye";
            else if (Camera.current.stereoActiveEye == Camera.MonoOrStereoscopicEye.Right)
                eyeName = "Right Eye";
            else if (Camera.current.stereoActiveEye == Camera.MonoOrStereoscopicEye.Mono)
                eyeName = "Mono";

            Debug.LogFormat(
                "Eye: {0} | Name: {1} | Rect: {2} | TargetTex: {3}",
                eyeName,
                Camera.current.name,
                Camera.current.rect,
                Camera.current.targetTexture != null ? Camera.current.targetTexture.name : "None"
            );
        }
    }
}
