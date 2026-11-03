using UnityEngine;

public interface IInteractable
{
    void CollisionWithPlayer();
    void CollisionWithPlayerDetection();
    void CollisionWithOtherObject(GameObject gameObj);
}
