using UnityEngine;

public abstract class Obstacle : MonoBehaviour , IInteractable
{
    public virtual void CollisionWithPlayer()
    {
    }

    public virtual void CollisionWithOtherObject(GameObject gameObj)
    {
    }
}
