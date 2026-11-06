using Sirenix.OdinInspector;
using UnityEngine;

public class RunningHumanObstacle : LiveObstacle
{
    [SerializeField]
    [FoldoutGroup("Movement")]
    private int _loopTileCount = 5;

    private MoveDirection _reverseDir;
    private Vector3 _initialPos;
    
    protected override void Start()
    {
        _initialPos = transform.position;
        _reverseDir = new MoveDirection{IsSimpleDir = false, CustomMoveDir = _moveDir.MoveDir * -1};
    }
    
    private void Update()
    {
        if (!_initialized)
            return;

        float distance = CalculateTileDelta();
    
        if (distance >= _loopTileCount - 1)
            InitializeMovement(_reverseDir);
        else if (distance <= 0.1f)
            InitializeMovement(_moveDir);
    }

    private float CalculateTileDelta() =>  Vector3.Distance(_initialPos, transform.position);
}
