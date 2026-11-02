using System;
using UnityEngine;

public class StaticObstacle : Obstacle
{
    private Collider _collider;
    
    private void Awake()
    {
        _collider = GetComponent<Collider>();
    }

    public void ToggleCollider()
    {
        if (_collider != null) 
            _collider.enabled = !_collider.enabled;
    }
}
