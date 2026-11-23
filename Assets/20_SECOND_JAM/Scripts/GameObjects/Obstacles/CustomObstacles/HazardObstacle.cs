using Sirenix.OdinInspector;
using UnityEngine;

public class HazardObstacle : LiveObstacle
{
    [SerializeField, FoldoutGroup("Initialization"), InlineEditor] 
    protected LiveObstacleSettingSO _settings;
    
    protected override LiveObstacleSettingSO _liveData => _settings;
    private void SetSpeed(float speed) => _movementSpeed = speed;

    public void InitializeHazardSpeed(Vector3 winPos, float levelDur)
    {
        float distance = Vector3.Distance(winPos, transform.position);
        float speed = distance / levelDur;
        SetSpeed(speed);
        InitializeMovement();
    }
}
