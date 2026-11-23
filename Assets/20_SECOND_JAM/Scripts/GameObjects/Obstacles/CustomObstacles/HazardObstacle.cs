using Sirenix.OdinInspector;
using UnityEngine;

public class HazardObstacle : LiveObstacle
{
    [SerializeField, FoldoutGroup("Setup"), InlineEditor] 
    protected LiveObstacleSettingSO _settings;
    
    protected override LiveObstacleSettingSO _liveData => _settings;
    private void SetSpeed(float speed)
    {
        _externalSpeedOverride = true;
        _movementSpeed = speed;
    }

    public void InitializeHazardSpeed(Vector3 winPos, float levelDur)
    {
        float distance = Vector3.Distance(winPos, transform.position);
        float speed = distance / levelDur;
        SetSpeed(speed);
        InitializeMovement();
    }
}
