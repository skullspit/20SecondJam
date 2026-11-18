using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using Unity.Cinemachine;
using UnityEngine;

public class AutoCameraAssignment : MonoBehaviour
{
    [SerializeField] private int _setPlaneDistance = 1;
    [ValueDropdown(nameof(GetSortingLayers))] [SerializeField]
    private string _sortingLayerName = "UI";
    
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
            SetCanvas();
            return;
        }

        if (Camera.main != null)
        {
            _canvas.worldCamera = Camera.main;
            SetCanvas();
        }
        else
            DebugLoggerManager.DebugLog($"No CinemachineBrain or MainCamera found in the scene.", this,
                DebuggerType.Systems, DebuggerMessageType.Warning);
    }

    private void SetCanvas()
    {
        _canvas.planeDistance = _setPlaneDistance;
        _canvas.sortingLayerName = _sortingLayerName;
    }
    
    public static IEnumerable<string> GetSortingLayers() => SortingLayer.layers.Select(layer => layer.name);

}
