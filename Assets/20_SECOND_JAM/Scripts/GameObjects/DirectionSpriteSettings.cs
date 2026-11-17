using Sirenix.OdinInspector;
using UnityEngine;

public class DirectionSpriteSettings : MonoBehaviour
{
    private const float FRAME_RATE = 2f;
    
    [SerializeField] private SpriteRenderer _sr;

    [Title("Sprites")]
    [SerializeField] private Sprite[] _nSprites;
    [SerializeField] private Sprite[] _eSprites;
    [SerializeField] private Sprite[] _sSprites;
    [SerializeField] private Sprite[] _wSprites;

    public void Initialize(SpriteRenderer sr)
    {
        _sr = sr;
    }
}
