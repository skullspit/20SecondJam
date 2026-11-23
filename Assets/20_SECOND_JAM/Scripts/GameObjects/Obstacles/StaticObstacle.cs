using System;
using Sirenix.OdinInspector;
using UnityEngine;

public class StaticObstacle : Obstacle
{
    [SerializeField, FoldoutGroup("Setup"), InlineEditor] 
    protected ObstacleSettingsSO _settings;
    protected override ObstacleSettingsSO _baseData => _settings;
}
