using System;
using Sirenix.OdinInspector;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class LiveObstacle : Obstacle
{
    [SerializeField] private bool _moveImmediately = true;
    [SerializeField] protected float _movementSpeed = 1;
    [SerializeField, HideLabel] private MoveDirection _moveDir;
    
    //setup
    private Rigidbody _rb;
    
    //state
    private bool _damagingState = true;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void Start()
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
    
    [System.Serializable]
    private struct MoveDirection
    {
        [SerializeField, HorizontalGroup]
        private bool _isSimpleDir;
        [SerializeField, ShowIf(nameof(_isSimpleDir)), EnumToggleButtons, HorizontalGroup]
        [LabelText("Movement Direction")]
        private SimpleDirections _simpleDir;
        [SerializeField, HideIf(nameof(_isSimpleDir)), HorizontalGroup]
        [LabelText("Movement Direction")]
        private Vector3 _moveDir;

        public Vector3 MoveDir => _isSimpleDir ? (_simpleDir switch {
            SimpleDirections.Up => Vector3.forward, 
            SimpleDirections.Down => Vector3.back, 
            SimpleDirections.Left => Vector3.left,
            SimpleDirections.Right => Vector3.right,
            _ => Vector3.down
        }) : _moveDir; 
        
        private enum SimpleDirections
        {
            Down,
            Up,
            Left,
            Right
        }
    }
}
