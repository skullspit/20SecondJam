using System.Collections;
using FMODUnity;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(DirectionSpriteAnimator))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class PlayerMovementController : MonoBehaviour , IDirectionSpriteSwappable
{
    private const int COLLISION_DETECTION_WIDTH = 50;
    private const int ACCELERATION_MULTIPLIER = 10;
    
    [SerializeField] 
    [FoldoutGroup("Setup")]
    private InputActionReference _moveAction;
    
    [SerializeField] 
    [FoldoutGroup("Settings")]
    private float _speed = 5f;
    
    [SerializeField] 
    [FoldoutGroup("Settings")]
    private float _acceleration = 20f;
    
    [FoldoutGroup("Settings")]
    [SerializeField]
    private float _deceleration = 10f;

    [SerializeField]
    [FoldoutGroup("Settings")]
    private int _collisionDetectionRange = 5;
    
    [SerializeField]
    [FoldoutGroup("Settings")]
    private LayerMask _interactableMask;
    [FoldoutGroup("Settings")]
    [Tooltip("The max number of obstacles to detect at a time. Try not to go too high")]
    [SerializeField] private int _maxResults = 50;
    
    //audio
    [SerializeField]
    [FoldoutGroup("Audio")]
    private EventReference _movementSound;
    [SerializeField] 
    [FoldoutGroup("Audio")]
    private EventReference _winSound;
    [SerializeField] 
    [FoldoutGroup("Audio")]
    private EventReference _lossSound;
    private bool _busyPlayingSound = false;
    
    [SerializeField]
    [FoldoutGroup("Debug")]
    private bool _drawDetectionRange = true;
    
    //setup
    private Rigidbody _rb;
    private Collider[] _results;
    private DirectionSpriteAnimator _dirSpriteAnimator;

    private float _actualAcc => _acceleration * ACCELERATION_MULTIPLIER;
    private float _actualDec => _deceleration * ACCELERATION_MULTIPLIER;
    public DirectionSpriteAnimator DirSpriteAnimator => _dirSpriteAnimator;
    public Vector3 LastPos => _lastPos;

    
    //runtime
    private bool _canMove = true;
    private Vector2 _moveInput;
    private Vector3 _moveDirection;
    private bool _isMoving;
    private Vector3 _lastPos;
    
    private void Awake()
    {        
        _canMove = true;
        _rb = GetComponent<Rigidbody>();
        _results = new Collider[_maxResults];
        _dirSpriteAnimator = GetComponent<DirectionSpriteAnimator>();
    }

    private void Start()
    {
        DetectObstaclesInRange();
    }

    private void FixedUpdate()
    {
        Move();
    }
    
    public void SetCanMove(bool canMove) => _canMove = canMove;
    
    private void Update()
    {
        if (_moveAction == null)
            return;

        if (!_canMove)
        {
            _moveInput = Vector2.zero;
            _moveDirection = Vector3.zero;
            return;
        }

        _moveInput = _moveAction.action.ReadValue<Vector2>(); 
        _moveDirection = new Vector3(_moveInput.x, 0f, _moveInput.y).normalized;
    }

    private void Move()
    {
        Vector3 targetVelocity = _moveDirection * _speed; 
        Vector3 currentFlatVelocity = new (_rb.linearVelocity.x, 0f, _rb.linearVelocity.z); 

        // determine if we are actively pushing a direction or letting go to ease down 
        float transitionRate = (_moveDirection.magnitude > 0.01f) ? _actualAcc : _actualDec; 

        currentFlatVelocity = Vector3.MoveTowards(currentFlatVelocity, targetVelocity, transitionRate * Time.fixedDeltaTime); 
    
        _rb.linearVelocity = new Vector3(currentFlatVelocity.x, _rb.linearVelocity.y, currentFlatVelocity.z); 

        if (currentFlatVelocity.magnitude <= 0.01f)
            return; 

        SetDir();
        MovementSound();
        DetectObstaclesInRange(); 
    }

    public void SetDir()
    {
        Vector3 delta = transform.position - _lastPos;
        Vector2 direction = new Vector2(delta.x, delta.z).normalized;
        _dirSpriteAnimator.SetDir(direction);
        _lastPos = transform.position;
    }
    
    private void DetectObstaclesInRange()
    {
        Transform t = transform;
        Vector3 centerPoint = t.position + t.forward * (_collisionDetectionRange * 0.5f);
        Vector3 halfExtents = new(COLLISION_DETECTION_WIDTH * 0.5f, 0.05f, _collisionDetectionRange * 0.5f);
        
        int count = Physics.OverlapBoxNonAlloc(
            centerPoint,
            halfExtents,
            _results,
            t.rotation,
            _interactableMask,
            QueryTriggerInteraction.Collide);
        
        for (int i = 0; i < count; i++)
        {
            if (_results[i].TryGetComponent(out IInteractable interactable))
                interactable.CollisionWithPlayerDetection();
        }
    }

    private void MovementSound()
    {
        if (!_busyPlayingSound)
        {
            SFXManager.PlaySFX(_movementSound);
            _busyPlayingSound = true;
            StartCoroutine(MovementSoundCooldownCoro());
        }
    }

    public void WinSound()
    {
        if (!_canMove) return;
        FindAnyObjectByType<MusicManager>().ToggleApplause(true);
        SFXManager.PlaySFX(_winSound);
    }

    public void LossSound()
    {
        if (!_canMove) return;
        SFXManager.PlaySFX(_lossSound);
    }

    private void OnDrawGizmos()
    {
        if (!_drawDetectionRange)
            return;
        Gizmos.color = new Color(0f, 1f, 1f, 0.1f);

        Vector3 referencePosition = transform.position;
        Vector3 forwardDirection = transform.forward;

        Vector3 centerPoint = referencePosition + forwardDirection * (_collisionDetectionRange * 0.5f);
        centerPoint += Vector3.forward * 0.5f;
        Vector3 boxSize = new(COLLISION_DETECTION_WIDTH, 0.1f, _collisionDetectionRange);

        Gizmos.DrawCube(centerPoint, boxSize);
    }

    private IEnumerator MovementSoundCooldownCoro()
    {
        yield return new WaitForSeconds(0.15f);
        _busyPlayingSound = false;
    }
}
