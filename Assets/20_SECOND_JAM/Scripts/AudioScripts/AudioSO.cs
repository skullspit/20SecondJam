using FMODUnity;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "AudioSO", menuName = "[LRP SOs]/AudioSO")]
public class AudioSO : ScriptableObject
{
    [field: SerializeField]
    public EventReference AudioRef { get; private set; }
    [field: SerializeField]
    public  float MaxAudioPlayerDistance { get; private set; } = 10f;
}
