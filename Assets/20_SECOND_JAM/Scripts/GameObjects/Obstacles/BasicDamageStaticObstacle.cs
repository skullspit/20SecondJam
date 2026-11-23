using UnityEngine;

public class BasicDamageStaticObstacle : StaticObstacle
{
    public override void CollisionWithPlayer()
    {
        if (!_damagingState)
            return;
        GameRoomManager.Instance.LoseGame();
    }
}
