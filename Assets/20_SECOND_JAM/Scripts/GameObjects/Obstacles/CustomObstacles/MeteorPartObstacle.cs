using Sirenix.OdinInspector;
using UnityEngine;

public class MeteorPartObstacle : LiveObstacle
{
    [SerializeField, FoldoutGroup("Setup"), InlineEditor] 
    protected LiveObstacleSettingSO _settings;

    protected override ObstacleSettingsSO _baseData { get; }
}
