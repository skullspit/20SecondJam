using Unity.Cinemachine;
using UnityEngine;

public class AutoCameraAssignment : MonoBehaviour
{
    private Canvas _canvas;
    private void Start()
    {
        _canvas = GetComponent<Canvas>();
        AssignCamera();
    }

    private void AssignCamera()
    {
        CinemachineBrain brain = FindFirstObjectByType<CinemachineBrain>();
        if (brain != null && brain.OutputCamera != null)
        {
            _canvas.worldCamera = brain.OutputCamera;
            return;
        }
        if (Camera.main != null)
            _canvas.worldCamera = Camera.main;
        else
            DebugLoggerManager.DebugLog($"No CinemachineBrain or MainCamera found in the scene.", this,
                DebuggerType.Systems, DebuggerMessageType.Warning);
    }
}
