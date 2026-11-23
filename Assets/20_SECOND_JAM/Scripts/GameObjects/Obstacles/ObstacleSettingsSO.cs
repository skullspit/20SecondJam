using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = nameof(ObstacleSettingsSO), menuName = "[LRP SOs]/Obstacle Settings/" + nameof(ObstacleSettingsSO))]
public class ObstacleSettingsSO : ScriptableObject
{
    [field: SerializeField, TitleGroup("Initialization")]
    public bool InitializeImmediately { get; private set; }
    [field: SerializeField, TitleGroup("Initialization")]
    public bool Locked  { get; private set; } = false;

    [field: SerializeField, TitleGroup("Setup"), InlineEditor]
    public AudioSO AudioSetting;
}
