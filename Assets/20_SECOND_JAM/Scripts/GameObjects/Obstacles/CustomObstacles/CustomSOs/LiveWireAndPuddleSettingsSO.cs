using System;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = nameof(LiveWireAndPuddleSettingsSO), menuName = "[LRP SOs]/Obstacle Settings/" + nameof(LiveWireAndPuddleSettingsSO))]
public class LiveWireAndPuddleSettingsSO : ObstacleSettingsSO
{
    //settings
    [field: SerializeField, TitleGroup("Settings"), TableList]
    public FlickerPattern[] _flickerPattern { get; private set; }

    [field: SerializeField, TitleGroup("Setup")]
    public Material LivePuddleMat { get; private set; }
    
    [Serializable]
    public struct FlickerPattern
    {
        public bool Live;
        public float Duration;
    }
}
