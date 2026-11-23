using System;
using UnityEngine;

public class StaticObstacle : Obstacle
{
    [SerializeField] protected LiveObstacleSettingSO _liveObstacleSetting;
    protected override ObstacleSettingsSO _baseData => _liveObstacleSetting;
}
