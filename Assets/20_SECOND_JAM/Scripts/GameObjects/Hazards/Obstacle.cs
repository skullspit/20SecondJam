using UnityEngine;

public abstract class Obstacle : MonoBehaviour , IInteractable
{
    protected bool _damagingState = true;
    protected Collider _collider;
    protected bool _initialized = false;
    
    protected virtual void Awake()
    {
        _collider = GetComponent<Collider>();
    }

    public void SetToggleCollider(bool enable)
    {
        if (_collider == null)
            _collider = GetComponent<Collider>();
        _collider.enabled = enable;
        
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
