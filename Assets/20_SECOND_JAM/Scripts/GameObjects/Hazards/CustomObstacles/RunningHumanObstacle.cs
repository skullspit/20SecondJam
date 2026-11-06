using System.Collections;
using Sirenix.OdinInspector;
using UnityEngine;

public class RunningHumanObstacle : LiveObstacle
{

    [SerializeField]
    [FoldoutGroup("Movement")]
    private int _loopTileCount = 5;

    //runtime
    private MoveDirection _reverseDir;
    private Vector3 _initialPos;
    private Coroutine _runningCoroutine;
    
    protected override void Start()
    {
        _initialPos = transform.position;
        _reverseDir = new MoveDirection{IsSimpleDir = false, CustomMoveDir = _moveDir.MoveDir * -1};
    }

    private void StartRunning()
    {
        if (_runningCoroutine != null)
            return;
        _runningCoroutine = StartCoroutine(LiveWireRoutine());
    }
    
    private IEnumerator LiveWireRoutine()
    {
        while (true)
        {
            float distance = CalculateTileDelta();
        
            if (distance >= _loopTileCount - 1)
                InitializeMovement(_reverseDir);
            else if (distance <= 0.1f)
                InitializeMovement(_moveDir);
            yield return new WaitForEndOfFrame();
        }
    }
    
    protected override void InitializeObject()
    {
        base.InitializeObject();
        StartRunning();
    }
    
    private float CalculateTileDelta() =>  Vector3.Distance(_initialPos, transform.position);
}
