using System;
using Sirenix.OdinInspector;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [BoxGroup("Setup References")]
    [SerializeField] private Transform _startPosition;
    [BoxGroup("Setup References")]
    [SerializeField] private Transform _winZone;
    [BoxGroup("Setup References")]
    [SerializeField] private HazardObstacle _hazard;

    [BoxGroup("Setup")]
    [SerializeField] private float _levelDuration = 20;
    
    private void Start()
    {
        GameRoomManager.Instance.RegisterCurrentLevelManager(this);
        GameRoomManager.Instance.InitializeGameRoom(_startPosition);
        _hazard.InitializeHazardSpeed(_winZone.position, _levelDuration);
    }
}
