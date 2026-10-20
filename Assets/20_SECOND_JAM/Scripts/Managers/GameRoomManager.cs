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
    private GameObject _player;
    
    private void Start()
    {
        InitializeGameRoom(null);
    }

    public void RegisterCurrentLevelManager(LevelManager currentLevelManager) => _currentLevelManager = currentLevelManager; 

    public void InitializeGameRoom(Transform startPos)
    {
        //get the in scene player
        _player = GameObject.FindWithTag("Player");

        if (_player == null)
        {
            DebugLoggerManager.DebugLog("No GameObject found with the 'Player' tag!", this, DebuggerType.Systems, DebuggerMessageType.Warning);
            return;
        }
        WinLoseUIManager.Instance.Hide(immediate: true);
        InitializePlayer(startPos);
        AssignFollowCamTarget();
    }

    private void AssignFollowCamTarget()
    {
        _playerCam.Follow = _player.transform;
        _playerCam.LookAt = _player.transform;
    }

    private void InitializePlayer(Transform startPos)
    {
        _player.TryGetComponent(out PlayerMovementController playerMovementController);
        playerMovementController?.SetCanMove(true);
        
        if (startPos != null)
            _player.transform.position = startPos.position;
    }
    
    //Game State 
    public void WinGame()
    {
        _player.TryGetComponent(out PlayerMovementController playerMovementController);
        playerMovementController?.SetCanMove(false);
        WinLoseUIManager.Instance.SetWinScreen();   
    }

    public void LoseGame()
    {
        _player.TryGetComponent(out PlayerMovementController playerMovementController);
        playerMovementController?.SetCanMove(false);
        WinLoseUIManager.Instance.SetLoseScreen();   
    }
    
}
