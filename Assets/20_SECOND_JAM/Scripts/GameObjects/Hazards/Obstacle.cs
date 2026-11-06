using Sirenix.OdinInspector;
using Sirenix.Utilities;
using UnityEngine;

public abstract class Obstacle : MonoBehaviour , IInteractable
{
    [SerializeField, FoldoutGroup("Initialization")]
    protected bool _initializeImmediately;
    [SerializeField, FoldoutGroup("Initialization")]
    protected GameObject[] _initializationObjects;
    
    protected bool _damagingState = true;
    protected Collider _collider;
    protected bool _initialized = false;
    
    protected virtual void Awake()
    {
        _collider = GetComponent<Collider>();
        _initializationObjects?.ForEach(i => i.SetActive(_initializeImmediately));
        _initialized = _initializeImmediately;
    }

    protected virtual void InitializeObject()
    {
        _initialized = true;
        _initializationObjects?.ForEach(i => i.SetActive(true));
    }
    
    public void SetDamagingState(bool damaging) => _damagingState = damaging;

    public virtual void CollisionWithPlayer()
    {
    }

    public virtual void CollisionWithPlayerDetection()
    {
        if (_initialized)
            return;
        InitializeObject();
    }

    public virtual void CollisionWithOtherObject(GameObject gameObj)
    {
    }
}
