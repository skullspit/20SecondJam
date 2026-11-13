using System.Linq;
using Sirenix.Utilities;
using Unity.Cinemachine;
using UnityEngine;

public class HazardObstacleDeleteSweep : MonoBehaviour, IInteractable
{
    [SerializeField, TagField] private string[] _tagsToIgnoreOnSweep;

    public void CollisionWithOtherObject(GameObject gameObj)
    {
        if (!_tagsToIgnoreOnSweep.IsNullOrEmpty() && _tagsToIgnoreOnSweep.Contains(gameObj.tag))
            return;
        gameObj.SetActive(false);
    }
    public void CollisionWithPlayer()
    {
    }

    public void CollisionWithPlayerDetection()
    {
    }

}
