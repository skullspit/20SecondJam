using Sirenix.OdinInspector;
using UnityEngine;

public class MeteorPartObstacle : LiveObstacle
{
    [SerializeField, FoldoutGroup("Initialization"), InlineEditor] 
    protected LiveObstacleSettingSO _settings;
}
