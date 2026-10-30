using UnityEngine;
using UnityEngine.InputSystem;
using FMOD.Studio;
using FMODUnity;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Collider))]
public class PlayerMovementController : MonoBehaviour
{
    [SerializeField]
    private float _stepDistance;

    [SerializeField]
    private float _collisionDetectTolerance = 0.4f;
    
    //setup
    private Rigidbody _rb;
    private Collider _collider;
    private Vector2 _moveInput;

    //runtime
    private bool _canMove = true;
    private readonly Collider[] _overlapResults = new Collider[5];
    
    //audio
    [SerializeField] private FMODUnity.EventReference _movementSound;
    [SerializeField] private FMODUnity.EventReference _winSound;
    [SerializeField] private FMODUnity.EventReference _lossSound;
    
    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _collider = GetComponent<Collider>();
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

        Move(moveDir);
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

        MovementSound();
        _rb.MovePosition(targetPos);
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
}
