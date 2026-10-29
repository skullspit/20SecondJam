using UnityEngine;

public class HazardObstacle : LiveObstacle
{   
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
        gameObj.SetActive(false);
    }
}
