using System;
using Sirenix.OdinInspector;
using Unity.Cinemachine;
using UnityEngine;

public class GameRoomManager : GenericSingleton<GameRoomManager>
{
    [Required, SerializeField]
    private CinemachineCamera _playerCam;

    private void Start()
    {
        InitializeGameRoom();
    }

    public void InitializeGameRoom()
    {
        AssignPlayerCam();
    }

    private void AssignPlayerCam()
    {
        GameObject player = GameObject.FindWithTag("Player");

        if (player == null)
        {
            DebugLoggerManager.DebugLog("No GameObject found with the 'Player' tag!", this, DebuggerType.Systems, DebuggerMessageType.Warning);
            return;
        }
        
        _playerCam.Follow = player.transform;
        _playerCam.LookAt = player.transform;
    }
    
    //Game State 
    public void WinGame()
    {
        WinLoseUIManager.Instance.SetWinScreen();   
    }

    public void LoseGame()
    {
        WinLoseUIManager.Instance.SetLoseScreen();   
    }
    
}
