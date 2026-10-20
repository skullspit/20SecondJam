using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovementController : MonoBehaviour
{
    [SerializeField]
    private float _stepDistance;
    
    private Rigidbody _rb;
    private Vector2 _moveInput;

    //runtime
    private bool _canMove = true;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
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

        Vector3 moveDirection = new Vector3(moveX, 0, moveZ);

        //if input is pressed
        if (moveDirection == Vector3.zero) 
            return;

        Vector3 targetPos = _rb.position + (moveDirection * _stepDistance);
        _rb.MovePosition(targetPos);
    }
}
