using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Rigidbody _rb;
    private Vector2 _moveInput;

    [SerializeField]
    private float _stepDistance;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (!context.started) return;

        _moveInput = context.ReadValue<Vector2>();

        //snap input to grid values
        float moveX = Mathf.Round(_moveInput.x);
        float moveZ = Mathf.Round(_moveInput.y);

        //prioritize one axis over another, to not allow 2 inputs at once
        if (Mathf.Abs(moveX) > 0 && Mathf.Abs(moveZ) > 0)
        {
            moveZ = 0;
        }

        Vector3 moveDirection = new Vector3(moveX, 0, moveZ);

        //if input is pressed
        if (moveDirection != Vector3.zero)
        {
            Vector3 targetPos = _rb.position + (moveDirection * _stepDistance);

            _rb.MovePosition(targetPos);
        }
    }
}
