using UnityEngine;

public class BasicDamageStaticObstacle : StaticObstacle
{
    public override void CollisionWithPlayer()
    {
        GameRoomManager.Instance.LoseGame();
    }
}
