using UnityEngine;

public class RunningHumanObstacle : LiveObstacle
{
    [SerializeField] private int _loopTileCount = 5;

    private MoveDirection _reverseDir;
    private Vector3 _initialPos;
    
    //runtime
    private bool _movementInitialized = false;
    
    protected override void Start()
    {
        _initialPos = transform.position;
        _reverseDir = new MoveDirection{IsSimpleDir = false, CustomMoveDir = _moveDir.MoveDir * -1};

        _movementInitialized = _moveImmediately;
    }
    private void Update()
    {
        if (!_movementInitialized)
            return;

        float distance = CalculateTileDelta();
    
        if (distance >= _loopTileCount - 1)
            InitializeMovement(_reverseDir);
        else if (distance <= 0.1f)
            InitializeMovement(_moveDir);
    }

    private void InitializeMovement(MoveDirection moveDir)
    {
        _rb.linearVelocity = moveDir.MoveDir * _movementSpeed; 
    }

    private float CalculateTileDelta() =>  Vector3.Distance(_initialPos, transform.position);
}
