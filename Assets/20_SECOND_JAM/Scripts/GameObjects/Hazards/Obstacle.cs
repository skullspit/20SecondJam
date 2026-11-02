using UnityEngine;

public abstract class Obstacle : MonoBehaviour , IInteractable
{
    protected bool _damagingState = true;
    public void SetDamagingState(bool damaging) => _damagingState = damaging;

    public virtual void CollisionWithPlayer()
    {
    }

    public virtual void CollisionWithOtherObject(GameObject gameObj)
    {
    }
}
