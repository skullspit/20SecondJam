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
    private bool _levelStateSet = false;
    
    //time 
    private float _gameLength = 0;
    private float _lastMatchEndTime;
    private float _startTime;
    
    public void RegisterCurrentLevelManager(LevelManager currentLevelManager) => _currentLevelManager = currentLevelManager; 

    public PlayerStateManager InitializeGameRoom(Transform startPos, PlayerStateManager playerPrefab)
    {
        ScreenBlurManager.Instance.UnblurScreen(0);
        Pause.UnPauseTime();
        _startTime = Time.time;
        _player = playerPrefab != null ? Instantiate(playerPrefab, startPos) : GameObject.FindWithTag("Player")?.GetComponent<PlayerStateManager>();
        
        if (_player == null)
        {
            DebugLoggerManager.DebugLog("No player prefab was set up in Level Manager and no GameObject found with the 'Player' tag!", this, DebuggerType.Systems, DebuggerMessageType.Warning);
            return null;
        }

        WinLoseUIManager.Instance.Hide(immediate: true);
        _player.InitializePlayer(startPos);
        AssignFollowCamTarget();
        return _player;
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
        _levelStateSet = true;
    }

    public void LoseGame()
    {
        _player?.KillPlayer();
        WinLoseUIManager.Instance.SetLoseScreen();
        CalculateGameTime();
        _levelStateSet = true;
    }

    private void CalculateGameTime()
    {
        _lastMatchEndTime = Time.time;
        _gameLength = _lastMatchEndTime - _startTime;
        
        DebugLoggerManager.DebugLog($"Game Time: {_gameLength}", this);
    }
    
}
