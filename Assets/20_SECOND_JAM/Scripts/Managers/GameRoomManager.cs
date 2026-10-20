using System;
using Sirenix.OdinInspector;
using Unity.Cinemachine;
using UnityEngine;

public class GameRoomManager : GenericSingleton<GameRoomManager>
{
    [Required, SerializeField]
    private CinemachineCamera _playerCam;

    private GameObject _player;
    
    private void Start()
    {
        InitializeGameRoom();
    }

    public void InitializeGameRoom()
    {
        _player = GameObject.FindWithTag("Player");

        if (_player == null)
        {
            DebugLoggerManager.DebugLog("No GameObject found with the 'Player' tag!", this, DebuggerType.Systems, DebuggerMessageType.Warning);
            return;
        }
        
        _player.TryGetComponent(out PlayerMovementController playerMovementController);
        playerMovementController?.SetCanMove(true);
        
        AssignPlayerCam();
    }

    private void AssignPlayerCam()
    {
        _playerCam.Follow = _player.transform;
        _playerCam.LookAt = _player.transform;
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
