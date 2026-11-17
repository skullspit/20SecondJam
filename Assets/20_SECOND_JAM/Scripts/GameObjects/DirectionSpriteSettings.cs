using Sirenix.OdinInspector;
using UnityEngine;

// Help from https://www.youtube.com/watch?v=NQN3rYGqqP8&t=1s
public class DirectionSpriteSettings : MonoBehaviour
{
    private const float MOVEMENT_TOLERANCE = 0.001f;

    [SerializeField] private SpriteRenderer _sr;
    [SerializeField] private bool _flipXOnDirChange = true;
    [SerializeField] private int _fps = 6;

    [Title("Sprites")]
    [SerializeField] private Sprite[] _nSprites;
    [SerializeField] private Sprite[] _eSprites;
    [SerializeField] private Sprite[] _sSprites;
    [SerializeField] private Sprite[] _wSprites;

    //runtimee 
    private Sprite _currentIdle;
    private float _idleTime;
    
    public void Initialize(SpriteRenderer sr)
    {
        _sr = sr;
    }

    public void SetDir(Vector2 dir)
    {
        if (dir.sqrMagnitude <= MOVEMENT_TOLERANCE)
            return;
        HandleSpriteFlipping(dir);

        Sprite[] dirSprites = GetSpriteDir(dir);
        if (dirSprites is null or { Length: 0 })
        {
            _idleTime = Time.time;
            if (_currentIdle != null)
                _sr.sprite = _currentIdle;
            return;
        }
        //pick the frame we want to play based on playtime
        float playTime = Time.time - _idleTime;
        int totalFrames = (int)(playTime * _fps);
        int frame = totalFrames % dirSprites.Length;

        _currentIdle = dirSprites[0];
        _sr.sprite = dirSprites[frame];
    }

    private void HandleSpriteFlipping(Vector2 dir)
    {
        if (!_flipXOnDirChange)
            return;
        _sr.flipX = dir.x switch
        {
            < -0.01f => true,
            > 0.01f => false,
            _ => _sr.flipX
        };
    }

    private Sprite[] GetSpriteDir(Vector2 dir)
    {
        return (dir.x, dir.y) switch
        {
            (_, > 0) => _nSprites, // north (up)
            (> 0, _) => _eSprites,  // east (right)
            (_, < 0) => _sSprites, // south (down)
            (< 0, _) => _wSprites,  // west (left)
            _ => null // idle (0, 0)
        };
    }
}
