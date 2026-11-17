using System.Collections;
using Sirenix.OdinInspector;
using UnityEngine;

[RequireComponent(typeof(DirectionSpriteSettings))]
public class RunningHumanObstacle : LiveObstacle , IDirectionSpriteSwappable
{
    [SerializeField] 
    [FoldoutGroup("Setup")]
    private DirectionSpriteSettings _dirSpriteSettings;

    [SerializeField]
    [FoldoutGroup("Movement")]
    private int _loopTileCount = 5;

    public DirectionSpriteSettings DirSpriteSettings => _dirSpriteSettings;
    public Vector3 LastPos => _lastPos;
    
    //runtime
    private Vector3 _lastPos;
    private MoveDirection _reverseDir;
    private Vector3 _initialPos;
    private Coroutine _runningCoroutine;
    
    protected override void Awake()
    {
        base.Awake();
        _dirSpriteSettings = GetComponent<DirectionSpriteSettings>();
    }
    
    protected override void Start()
    {
        _initialPos = transform.position;
        _reverseDir = new MoveDirection{IsSimpleDir = false, CustomMoveDir = _moveDir.MoveDir * -1};
    }

    private void StartRunning()
    {
        if (_runningCoroutine != null)
            return;
        _runningCoroutine = StartCoroutine(RunRoutine());
    }
    
    private IEnumerator RunRoutine()
    {
        while (true)
        {
            float distance = CalculateTileDelta();
        
            if (distance >= _loopTileCount - 1)
                InitializeMovement(_reverseDir);
            else if (distance <= 0.1f)
                InitializeMovement(_moveDir);
            SetDir();
            yield return new WaitForEndOfFrame();
        }
    }
    
    public override void InitializeObject()
    {
        base.InitializeObject();
        StartRunning();
    }
    
    private float CalculateTileDelta() =>  Vector3.Distance(_initialPos, transform.position);
    
    public void SetDir()
    {
        Vector3 delta = transform.position - _lastPos;
        Vector2 direction = new Vector2(delta.x, delta.z).normalized;
        _dirSpriteSettings.SetDir(direction);
        _lastPos = transform.position;
    }
}
