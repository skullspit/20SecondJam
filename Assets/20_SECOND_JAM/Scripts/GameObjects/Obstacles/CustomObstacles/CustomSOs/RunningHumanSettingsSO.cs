using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = nameof(RunningHumanSettingsSO), menuName = "[LRP SOs]/Obstacle Settings/" + nameof(RunningHumanSettingsSO))]
public class RunningHumanSettingsSO : LiveObstacleSettingSO
{
    [field: SerializeField, TitleGroup("Movement")]
    public int LoopTileCount { get; private set; } = 5;

}
