using System.Linq;
using Sirenix.Utilities;
using Unity.Cinemachine;
using UnityEngine;

public class HazardObstacle : LiveObstacle
{
    [SerializeField, TagField] private string[] _tagsToIgnoreOnSweep;
    
    private void SetSpeed(float speed) => _movementSpeed = speed;
    
    public void InitializeHazardSpeed(Vector3 winPos, float levelDur)
    {
        float distance = Vector3.Distance(winPos, transform.position);
        float speed = distance / levelDur;
        SetSpeed(speed);
        InitializeMovement();
    }

    public override void CollisionWithOtherObject(GameObject gameObj)
    {
        if (!_tagsToIgnoreOnSweep.IsNullOrEmpty() && _tagsToIgnoreOnSweep.Contains(gameObj.tag))
            return;
        gameObj.SetActive(false);
    }
}
