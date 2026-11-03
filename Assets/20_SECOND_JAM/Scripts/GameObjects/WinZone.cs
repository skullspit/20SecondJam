using UnityEngine;

public class WinZone : MonoBehaviour , IInteractable
{
    public void CollisionWithPlayer()
    {
        GameRoomManager.Instance.WinGame();
    }

    public void CollisionWithPlayerDetection()
    {
    }

    public void CollisionWithOtherObject(GameObject gameObj)
    {
    }
}
