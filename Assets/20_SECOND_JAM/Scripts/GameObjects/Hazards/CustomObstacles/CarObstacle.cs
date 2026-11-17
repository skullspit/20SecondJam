using Sirenix.OdinInspector;
using UnityEngine;

[RequireComponent(typeof(DirectionSpriteSettings))]
public class CarObstacle : LiveObstacle , IDirectionSpriteSwappable
{
    [SerializeField] 
    [FoldoutGroup("Setup")]
    private DirectionSpriteSettings _dirSpriteSettings;
    
    public Vector3 LastPos => _lastPos;
    public DirectionSpriteSettings DirSpriteSettings => _dirSpriteSettings;

    //runtime
    private Vector3 _lastPos;

    protected override void Awake()
    {
        base.Awake();
        _dirSpriteSettings = GetComponent<DirectionSpriteSettings>();
    }


    private void Update()
    {
        if (_initialized)
            SetDir();
    }

    public void SetDir()
    {
        Vector3 delta = transform.position - _lastPos;
        Vector2 direction = new Vector2(delta.x, delta.z).normalized;
        _dirSpriteSettings.SetDir(direction);
        _lastPos = transform.position;
    }
}
