using Sirenix.OdinInspector;
using Sirenix.Utilities;
using UnityEngine;

public abstract class Obstacle : MonoBehaviour , IInteractable
{
    [SerializeField, FoldoutGroup("Initialization")]
    protected bool _initializeImmediately;
    [SerializeField, FoldoutGroup("Initialization")]
    protected GameObject[] _initializationObjects;

    [SerializeField, FoldoutGroup("Initialization")]
    private bool _locked = false;
    
    protected bool _damagingState = true;
    protected Collider _collider;
    protected bool _initialized = false;
    
    protected virtual void Awake()
    {
        _collider = GetComponent<Collider>();
        _initializationObjects?.ForEach(i => i.SetActive(_initializeImmediately));
        _initialized = _initializeImmediately;
    }

    public virtual void InitializeObject()
    {
        if (_locked)
            return;
        _initialized = true;
        _initializationObjects?.ForEach(i => i.SetActive(true));
    }
    
    public void SetDamagingState(bool damaging) => _damagingState = damaging;

    public virtual void CollisionWithPlayer()
    {
    }

    public virtual void CollisionWithPlayerDetection()
    {
        if (_initialized || _locked)
            return;
        InitializeObject();
    }

    public virtual void CollisionWithOtherObject(GameObject gameObj)
    {
    }

    public void Lock() => _locked = true;

    public void Unlock() => _locked = false;
}
