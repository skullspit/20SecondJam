using System;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class LiveObstacle : Obstacle
{
    // public const int MAX_PRELOAD_TILE_RANGE = 10;
    
    [SerializeField]
    [FoldoutGroup("Initialization")]
    protected GameObject[] _initializationObjects;
    
    [SerializeField]
    [FoldoutGroup("Initialization")]
    protected bool _moveImmediately = true;
    
    // [SerializeField]
    // [FoldoutGroup("Initialization")]
    // [HideIf(nameof(_moveImmediately))]
    // private bool _moveWhenInPlayerRadius = true;    
    //
    // [SerializeField]
    // [FoldoutGroup("Initialization")]
    // [Tooltip("How many tiles ahead of the player's detection radius should this obstacle move?")]
    // [[HideIf(nameof(_moveImmediately))], DisableIf(nameof(_moveWhenInPlayerRadius))]
    // [PropertyRange(1, MAX_PRELOAD_TILE_RANGE)]
    // private int _preloadMovementTileCount = 1;
    
    [SerializeField]
    [FoldoutGroup("Movement")]
    protected float _movementSpeed = 1;
    [SerializeField, HideLabel] 
    [FoldoutGroup("Movement")]
    protected MoveDirection _moveDir;
        
    // [SerializeField]
    // [FoldoutGroup("Debug")]
    // private bool _drawDetectionRange = true;

    
    //setup
    protected Rigidbody _rb;
    
    //state
    private bool _damagingState = true;
    // public int PreloadTileCount => _preloadMovementTileCount;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        if (!_moveImmediately)
            _initializationObjects?.ForEach(i => i.SetActive(false));
    }

    protected virtual void Start()
    {
        if (_moveImmediately)
            InitializeMovement();
    }

    protected void InitializeMovement()
    {
        _rb.linearVelocity = _moveDir.MoveDir * _movementSpeed; 
    }
    
    private void SetDamagingState(bool damaging) => _damagingState = damaging;
    
    public override void CollisionWithPlayer()
    {
        if (_damagingState)
            GameRoomManager.Instance.LoseGame();
    }

    public override void CollisionWithOtherObject(GameObject gameObj)
    {
        _initializationObjects?.ForEach(i => i.SetActive(true));

        InitializeMovement();
    }
    
    // private void OnDrawGizmos()
    // {
    //     if (!_drawDetectionRange || (!_moveImmediately && !_manualMovement && _moveWhenInPlayerRadius))
    //         return;
    //     Gizmos.color = new Color(0f, 1f, 1f, 0.1f);
    //
    //     Vector3 referencePosition = transform.position;
    //     Vector3 forwardDirection = transform.forward * -1;
    //
    //     Vector3 centerPoint = referencePosition + (forwardDirection * (_preloadMovementTileCount * 0.5f));
    //     Vector3 boxSize = new(PlayerMovementController.COLLISION_DETECTION_WIDTH, 0.1f, _preloadMovementTileCount);
    //
    //     Gizmos.DrawCube(centerPoint, boxSize);
    // }

    [System.Serializable]
    protected struct MoveDirection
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
