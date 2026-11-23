using System;
using Sirenix.OdinInspector;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class LiveObstacle : Obstacle
{
    protected LiveObstacleSettingSO _liveObstacleSetting;
    protected virtual LiveObstacleSettingSO _liveData => _liveObstacleSetting;
    protected override ObstacleSettingsSO _baseData => _liveData;
    
    [SerializeField, FoldoutGroup("Initialization")]
    protected bool _useSOMovementSettings = true;
    [SerializeField, FoldoutGroup("Movement"), HideIf(nameof(_useSOMovementSettings))]
    protected float _movementSpeed = 1;
    [SerializeField, FoldoutGroup("Movement"), HideLabel, HideIf(nameof(_useSOMovementSettings))]
    protected MoveDirection _moveDir;

    //runtime
    protected float _moveSpeed;
    protected MoveDirection _moveDirection;
    
    //setup
    private Rigidbody _rb;

    protected override void Awake()
    {
        _moveSpeed = _useSOMovementSettings && _liveData != null ? _liveData.MovementSpeed : _movementSpeed;
        _moveDirection = _useSOMovementSettings && _liveData != null ?  _liveData.MoveDir : _moveDir;
        base.Awake();
        _rb = GetComponent<Rigidbody>();
    }

    protected virtual void Start()
    {
        if (!_liveData.MoveImmediately || !_baseData.InitializeImmediately)
            return;
        _initialized = true;
        InitializeMovement();
    }

    public void InitializeMovement(MoveDirection dir)
    {
        _rb.linearVelocity = dir.MoveDir * _moveSpeed; 
    }
    
    protected void InitializeMovement() => InitializeMovement(_moveDirection);
    public void OverrideMoveDir(MoveDirection moveDir) => _moveDirection = moveDir;

    //collision events
    public override void CollisionWithPlayer()
    {
        if (_damagingState)
            GameRoomManager.Instance.LoseGame();
    }

    public override void InitializeObject()
    {
        base.InitializeObject();
        InitializeMovement();
    }

    [Serializable]
    public struct MoveDirection
    {
        [SerializeField, HorizontalGroup]
        public bool IsSimpleDir;
        [SerializeField, ShowIf(nameof(IsSimpleDir)), EnumToggleButtons, HorizontalGroup]
        [LabelText("Movement Direction")]
        private SimpleDirections _simpleDir;
        [SerializeField, HideIf(nameof(IsSimpleDir)), HorizontalGroup]
        [LabelText("Movement Direction")]
        public Vector3 CustomMoveDir;

        public Vector3 MoveDir => IsSimpleDir ? (_simpleDir switch {
            SimpleDirections.Up => Vector3.forward, 
            SimpleDirections.Down => Vector3.back, 
            SimpleDirections.Left => Vector3.left,
            SimpleDirections.Right => Vector3.right,
            _ => Vector3.down
        }) : CustomMoveDir; 
        
        private enum SimpleDirections
        {
            Down,
            Up,
            Left,
            Right
        }
    }
}
