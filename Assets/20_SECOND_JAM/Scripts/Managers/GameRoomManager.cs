using System;
using Sirenix.OdinInspector;
using Unity.Cinemachine;
using UnityEngine;

public class GameRoomManager : GenericSingleton<GameRoomManager>
{
    [Required, SerializeField]
    private CinemachineCamera _playerCam;

    //runtime
    private LevelManager _currentLevelManager;
    private PlayerStateManager _player;
    
    //time 
    private float _gameLength = 0;
    private float _lastMatchEndTime;
    private float _startTime;
    
    private void Start()
    {
        InitializeGameRoom(null);
    }

    public void RegisterCurrentLevelManager(LevelManager currentLevelManager) => _currentLevelManager = currentLevelManager; 

    public void InitializeGameRoom(Transform startPos)
    {
        _startTime = Time.time;
        
        //get the in scene player
        _player = GameObject.FindWithTag("Player")?.GetComponent<PlayerStateManager>();

        if (_player == null)
        {
            DebugLoggerManager.DebugLog("No GameObject found with the 'Player' tag!", this, DebuggerType.Systems, DebuggerMessageType.Warning);
            return;
        }
        
        WinLoseUIManager.Instance.Hide(immediate: true);
        _player.InitializePlayer(startPos);
        AssignFollowCamTarget();
    }

    private void AssignFollowCamTarget()
    {
        _playerCam.Follow = _player.transform;
        _playerCam.LookAt = _player.transform;
    }

    //Game State 
    public void WinGame()
    {
        _player?.WinPlayer();
        WinLoseUIManager.Instance.SetWinScreen();
        CalculateGameTime();
    }

    public void LoseGame()
    {
        _player?.KillPlayer();
        WinLoseUIManager.Instance.SetLoseScreen();
        CalculateGameTime();
    }

    private void CalculateGameTime()
    {
        _lastMatchEndTime = Time.time;
        _gameLength = _lastMatchEndTime - _startTime;
        
        DebugLoggerManager.DebugLog($"Game Time: {_gameLength}", this);
    }
    
}
