using UnityEngine;

public abstract class Obstacle : MonoBehaviour , IInteractable
{
    protected bool _damagingState = true;
    protected Collider _collider;
    protected bool _initialized = false;
    
    private void Awake()
    {
        _collider = GetComponent<Collider>();
    }

    public void ToggleCollider()
    {
        if (_collider != null) 
            _collider.enabled = !_collider.enabled;
    }
    
    public void SetDamagingState(bool damaging) => _damagingState = damaging;

    public virtual void CollisionWithPlayer()
    {
    }

    public virtual void CollisionWithPlayerDetection()
    {
    }

    public virtual void CollisionWithOtherObject(GameObject gameObj)
    {
    }
}
