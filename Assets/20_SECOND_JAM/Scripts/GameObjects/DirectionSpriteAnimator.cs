using Sirenix.OdinInspector;
using UnityEngine;

// Help from https://www.youtube.com/watch?v=NQN3rYGqqP8&t=1s
public class DirectionSpriteAnimator : MonoBehaviour
{
    [Title("Setup")]
    [SerializeField] private SpriteRenderer _sr;
    [SerializeField, ShowIf(nameof(_flipObjectSetting))] private SpriteRenderer _go;
    [SerializeField, InlineEditor] private DirectionSpriteSettingsSO _settings;

    private bool _flipObjectSetting => _settings && _settings.FlipObject;
    private bool _flipXOnDirChangeSetting => _settings && _settings.FlipXOnDirChange;
    private int _fpsSetting => _settings ? _settings.FPS : DirectionSpriteSettingsSO.DEFAULT_FPS;
    
    //runtime
    private Sprite _currentIdle;
    private float _idleTime;

    public void SetDir(Vector2 dir)
    {
        if (dir.sqrMagnitude <= DirectionSpriteSettingsSO.MOVEMENT_TOLERANCE)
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
        int totalFrames = (int)(playTime * _fpsSetting);
        int frame = totalFrames % dirSprites.Length;

        _currentIdle = dirSprites[0];
        _sr.sprite = dirSprites[frame];
    }

    private void HandleSpriteFlipping(Vector2 dir)
    {
        if (_flipObjectSetting && _go != null)
            if (dir.x < -0.01f)
                _go.transform.localEulerAngles = new Vector3(0f, 180f, 0f);
            else if (dir.x > 0.01f)
                _go.transform.localEulerAngles = Vector3.zero;
        
        if (!_flipXOnDirChangeSetting)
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
            (_, > 0) => _settings.NSprites, // north (up)
            (> 0, _) => _settings.ESprites,  // east (right)
            (_, < 0) => _settings.SSprites, // south (down)
            (< 0, _) => _settings.WSprites,  // west (left)
            _ => null // idle (0, 0)
        };
    }

}
