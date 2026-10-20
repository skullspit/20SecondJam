using UnityEngine;

public class WinZone : MonoBehaviour , IInteractable
{
    public void CollisionWithPlayer()
    {
        DebugLoggerManager.DebugLog(gameObject.name, this);
    }

    public void CollisionWithOtherObject()
    {
    }
}
