using System;
using Sirenix.Utilities;
using UnityEngine;

public class ObstacleTriggerPoint : MonoBehaviour, IInteractable
{
    [SerializeField]
    private Obstacle[] _controlledObstacles;

    private void Start()
    {
        _controlledObstacles.ForEach(i => i.Lock());
    }

    public void CollisionWithPlayer()
    {
        _controlledObstacles.ForEach(i =>
        {
            i.Unlock();
            i.InitializeObject();
        });
    }

    public void CollisionWithPlayerDetection()
    {
    }

    public void CollisionWithOtherObject(GameObject gameObj)
    {
    }
}
