using System;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class LiveObstacle : Obstacle
{
    [SerializeField]
    [FoldoutGroup("Initialization")]
    protected GameObject[] _initializationObjects;
    
    [SerializeField]
    [FoldoutGroup("Initialization")]
    protected bool _moveImmediately = true;
    
    [SerializeField]
    [FoldoutGroup("Movement")]
    protected float _movementSpeed = 1;
    [SerializeField, HideLabel] 
    [FoldoutGroup("Movement")]
    protected MoveDirection _moveDir;
    
    //setup
    protected Rigidbody _rb;
    
    //state
    private bool _damagingState = true;
    protected bool _initialized = false;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _initializationObjects?.ForEach(i => i.SetActive(false));
    }

    protected virtual void Start()
    {
        if (_moveImmediately)
            InitializeMovement();
    }

    protected void InitializeMovement(MoveDirection dir)
    {
        _initialized = true;
        _initializationObjects?.ForEach(i => i.SetActive(true));
        _rb.linearVelocity = dir.MoveDir * _movementSpeed; 
    }
    public void InitializeMovement() => InitializeMovement(_moveDir);
    
    private void SetDamagingState(bool damaging) => _damagingState = damaging;
    
    //collision events
    public override void CollisionWithPlayer()
    {
        if (_damagingState)
            GameRoomManager.Instance.LoseGame();
    }

    public override void CollisionWithOtherObject(GameObject gameObj)
    {
        if (_initialized)
            return;
        InitializeMovement();
    }
    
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
