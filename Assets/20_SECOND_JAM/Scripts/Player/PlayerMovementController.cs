using System;
using FMODUnity;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class PlayerMovementController : MonoBehaviour
{
    public const int COLLISION_DETECTION_WIDTH = 20;
    
    [SerializeField]
    [FoldoutGroup("Settings")]
    private float _stepDistance;
    [SerializeField]
    [FoldoutGroup("Settings")]
    private float _collisionDetectTolerance = 0.4f;

    [SerializeField]
    [FoldoutGroup("Settings")]
    private int _collisionDetectionRange = 5;

    // private int _collisionDetectionRangeWithPreloadRange => _collisionDetectionRange + LiveObstacle.MAX_PRELOAD_TILE_RANGE;
    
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
    
    [SerializeField]
    [FoldoutGroup("Debug")]
    private bool _drawDetectionRange = true;
    
    //setup
    private Rigidbody _rb;
    private Collider _collider;
    private Vector2 _moveInput;
    private readonly Collider[] _results = new Collider[20];
    // private readonly Collider[] _preCollisionResults = new Collider[20];

    //runtime
    private bool _canMove = true;
    private readonly Collider[] _overlapResults = new Collider[5];
    
    
    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _collider = GetComponent<Collider>();
        DetectObstaclesInRange();
    }

    public void SetCanMove(bool canMove) => _canMove = canMove;
    
    public void OnMove(InputAction.CallbackContext context)
    {
        if (!_canMove)
            return;
        if (!context.started)
            return;

        _moveInput = context.ReadValue<Vector2>();

        //snap input to grid values
        float moveX = Mathf.Round(_moveInput.x);
        float moveZ = Mathf.Round(_moveInput.y);

        //prioritize one axis over another, to not allow 2 inputs at once
        if (Mathf.Abs(moveX) > 0 && Mathf.Abs(moveZ) > 0)
            moveZ = 0;

        Vector3 moveDir = new(moveX, 0, moveZ);

        //if input is pressed
        if (moveDir == Vector3.zero) 
            return;

        MovementSound();
        Move(moveDir);
        DetectObstaclesInRange();
    }

    private void Move(Vector3 moveDir)
    {
        Vector3 targetPos = _rb.position + (moveDir * _stepDistance);

        int numFound = Physics.OverlapSphereNonAlloc(targetPos, _collisionDetectTolerance, _overlapResults);

        for (int i = 0; i < numFound; i++)
        {
            Collider col = _overlapResults[i];
            if (col == _collider || col.isTrigger) continue;
            return;
        }

        _rb.MovePosition(targetPos);
    }

    private void DetectObstaclesInRange()
    {
        Vector3 referencePosition = transform.position;
        Vector3 forwardDirection = transform.forward;

        Vector3 centerPoint = referencePosition + (forwardDirection * (_collisionDetectionRange * 0.5f));
        Vector3 boxSize = new(COLLISION_DETECTION_WIDTH, 0.1f, _collisionDetectionRange);
        
        // Vector3 preLoadCenterPoint = referencePosition + (forwardDirection * (_collisionDetectionRangeWithPreloadRange * 0.5f));
        // Vector3 preLoadBoxSize = new(COLLISION_DETECTION_WIDTH, 0.1f, _collisionDetectionRangeWithPreloadRange);
        
        Physics.OverlapBoxNonAlloc(centerPoint, boxSize * 0.5f, _results, transform.rotation);
        // Physics.OverlapBoxNonAlloc(preLoadCenterPoint, preLoadBoxSize * 0.5f, _preCollisionResults, transform.rotation);
        foreach (Collider result in _results)
        {
            if (result == null)
                return;
            if (result.TryGetComponent(out IInteractable interactable))
                interactable.CollisionWithOtherObject(gameObject);
        }
        // foreach (Collider result in _preCollisionResults)
        // {
        //     if (result == null)
        //         return;
        //     if (result.TryGetComponent(out IInteractable interactable) && result.TryGetComponent(out LiveObstacle obstacle))
        //     {
        //         interactable.CollisionWithOtherObject(gameObject);
        //     }
        // }
    }

    private void MovementSound()
    {
        if (string.IsNullOrEmpty(_movementSound.Path)) return;
        SFXManager.PlaySFX(_movementSound);
    }

    public void WinSound()
    {
        if (string.IsNullOrEmpty(_winSound.Path)) return;
        SFXManager.PlaySFX(_winSound);
    }

    public void LossSound()
    {
        if (string.IsNullOrEmpty(_lossSound.Path)) return;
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
}
