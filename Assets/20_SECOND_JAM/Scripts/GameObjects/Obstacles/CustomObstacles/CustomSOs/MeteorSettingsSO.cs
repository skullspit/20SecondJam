using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = nameof(MeteorSettingsSO), menuName = "[LRP SOs]/Obstacle Settings/" + nameof(MeteorSettingsSO))]
public class MeteorSettingsSO : ObstacleSettingsSO
{
    public const float FULL_SHADOW_ALPHA = 0.8f;
    public const float METEOR_PHASE_TRANSITION_TIME = 0.2f;
    public const int DEFAULT_RADIUS = 1;
    
    [field: SerializeField, TitleGroup("Settings"), Range(1f, 5)] 
    public int Radius { get; private set; } = 3;
    [field: SerializeField, TitleGroup("Settings")] 
    public  float ShadowFadeTime { get; private set; } = 2f;
    [field: SerializeField, TitleGroup("Settings")] 
    public  float MeteorDropTime { get; private set; } = 2f;
}
