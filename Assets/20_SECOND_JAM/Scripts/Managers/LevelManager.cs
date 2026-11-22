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
    [SerializeField] private WinLoseUIManager.AlienName _alienName = WinLoseUIManager.AlienName.PLORPO;
    [BoxGroup("Setup")]
    [SerializeField] private PlayerStateManager _levelPlayer;
    [BoxGroup("Setup")]
    [SerializeField] private Sprite _winConditionSprite;
    [BoxGroup("Setup")]
    [SerializeField] private Sprite _playerIcon;
    [BoxGroup("Setup")]
    [SerializeField] private Gradient _playerColor;
    [BoxGroup("Setup")]
    [SerializeField] private Sprite _hazardIcon;
    [BoxGroup("Setup")]
    [SerializeField] private Gradient _hazardColor;
    [BoxGroup("Setup")]
    [SerializeField] private SceneField _nextLevel;

    [BoxGroup("Debug")]
    [SerializeField] private bool _useDebugStartPos;
    [BoxGroup("Debug")]
    [SerializeField] private Transform _debugStartPosition;
    //runtime 
    private PlayerStateManager _player;
    private Vector3 _hazardInitPos;
    private float _maxDist;
    
    
    private void Start()
    {
        GameRoomManager.Instance.RegisterCurrentLevelManager(this);

        Transform startPos = _useDebugStartPos ?
            _debugStartPosition 
                ? _debugStartPosition : _startPosition 
            : _startPosition;
        
        _player = GameRoomManager.Instance.InitializeGameRoom(startPos, _levelPlayer);
        HUDManager.Instance.Initialize(_hazardIcon, _hazardColor, _playerIcon, _playerColor, _winConditionSprite);
        if (_hazard == null)
            return;
        _hazard.InitializeHazardSpeed(_winZone.position, _levelDuration);
        _hazardInitPos = _hazard.transform.position;
        _maxDist = Vector3.Distance(_winZone.position, _hazardInitPos);
        WinLoseUIManager.Instance.InitializeWinLose(_alienName, _nextLevel);
    }

    private void Update() => HUDManager.Instance.SetSlider(distanceFromGoal(_hazard.gameObject), distanceFromGoal(_player.gameObject));
    
    private float distanceFromGoal(GameObject obj)
    {
        float currDist = Vector3.Distance(_winZone.position, obj.transform.position);
        return Mathf.InverseLerp(_maxDist, 0, currDist);
    }
}