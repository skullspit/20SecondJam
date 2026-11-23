using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = nameof(LiveObstacleSettingSO), menuName = "[LRP SOs]/Obstacle Settings/" + nameof(LiveObstacleSettingSO))]
public class LiveObstacleSettingSO : ObstacleSettingsSO
{
    [field: SerializeField, TitleGroup("Initialization")]
    protected bool MoveImmediately { get; private set; } = true;
    
    [field: SerializeField, TitleGroup("Movement")]
    public float MovementSpeed { get; private set; } = 1;
    
    [field: SerializeField, TitleGroup("Movement"), HideLabel]
    public LiveObstacle.MoveDirection MoveDir { get; private set; }
}
