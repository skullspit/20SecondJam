using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class LiveObstacle : Obstacle
{
    private const float MOVE_SPEED_MULTIPLIER = 50;
    
    [SerializeField] private float _movementSpeed = 1;
    [SerializeField] private Vector3 _moveDir;

    private float _speed => MOVE_SPEED_MULTIPLIER * _movementSpeed;
    
    //setup
    private Rigidbody _rb;
    
    //state
    private bool _damagingState = true;

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        InitializeMovement();
    }

    private void InitializeMovement()
    {
        _rb.AddForce(_moveDir * _speed, ForceMode.Acceleration);
    }
    
    private void SetDamagingState(bool damaging) => _damagingState = damaging;
    
    public override void CollisionWithPlayer()
    {
        if (_damagingState)
            GameRoomManager.Instance.LoseGame();
    }
}
