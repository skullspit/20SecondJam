using UnityEngine;

public interface IInteractable
{
    void CollisionWithPlayer();
    void CollisionWithOtherObject(GameObject gameObj);
}
