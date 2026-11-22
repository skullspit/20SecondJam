using System;
using UnityEngine;

public class PlayerStateManager : MonoBehaviour
{
    //runtime
    private PlayerMovementController _pMovementCon;
    private CollisionController _collisionCon;
    
    
    private void Start()
    {
        _pMovementCon = GetComponent<PlayerMovementController>();
        _collisionCon = GetComponent<CollisionController>();
    }

    public void InitializePlayer(Transform startPos)
    {
        gameObject.SetActive(true);
        _pMovementCon?.SetCanMove(true);
        
        if (startPos != null)
            transform.position = startPos.position;
    }

    public void WinPlayer()
    {
        _pMovementCon?.WinSound();
        _pMovementCon?.SetCanMove(false);
    }
    public void KillPlayer()
    {
        _pMovementCon.LossSound();
        _pMovementCon?.SetCanMove(false);
        gameObject.SetActive(false);
    }

    public void SetCanMove(bool canMove) => _pMovementCon.SetCanMove(canMove);
}
