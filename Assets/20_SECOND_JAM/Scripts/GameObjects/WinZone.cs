using UnityEngine;

public class WinZone : MonoBehaviour , IInteractable
{
    //runtime
    private bool _won = false;
    
    public void CollisionWithPlayer()
    {
        if (_won)
            return;
        _won = true;
        GameRoomManager.Instance.WinGame();
    }

    public void CollisionWithPlayerDetection()
    {
    }

    public void CollisionWithOtherObject(GameObject gameObj)
    {
    }
}
