using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(fileName = "DirectionSpriteSettingsSO", menuName = "[LRP SOs]/DirectionSpriteSettingsSO")]
public class DirectionSpriteSettingsSO : ScriptableObject
{
    public const float MOVEMENT_TOLERANCE = 0.001f;
    public const int DEFAULT_FPS = 6;

    [field: SerializeField] public bool FlipXOnDirChange { get; private set;  } = true;
    [field: SerializeField] public bool FlipObject { get; private set;  } = false;
    [field: SerializeField] public int FPS { get; private set;  } = 6;
    [field: SerializeField] public Sprite[] NSprites;
    [field: SerializeField] public Sprite[] ESprites;
    [field: SerializeField] public Sprite[] SSprites;
    [field: SerializeField] public Sprite[] WSprites;
}
