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
    //player
    [BoxGroup("Setup")]
    [SerializeField] private PlayerStateManager _levelPlayer;
    [BoxGroup("Setup")]
    [SerializeField] private Sprite _playerIcon;
    [BoxGroup("Setup")]
    [SerializeField] private Color _playerColor;
    
    private void Start()
    {
        GameRoomManager.Instance.RegisterCurrentLevelManager(this);
        GameRoomManager.Instance.InitializeGameRoom(_startPosition, _levelPlayer);
        HUDManager.Instance.Initialize(_playerIcon, _playerColor);
        _hazard?.InitializeHazardSpeed(_winZone.position, _levelDuration);
    }
}