using Sirenix.OdinInspector;
using UnityEngine;

// Help from https://www.youtube.com/watch?v=NQN3rYGqqP8&t=1s
public class DirectionSpriteSettings : MonoBehaviour
{
    private const float MOVEMENT_TOLERANCE = 0.001f;
    private const float PIXEL_PER_UNIT = 100f;

    
    [Title("Setup")]
    [SerializeField] private SpriteRenderer _sr;
    [SerializeField, ShowIf(nameof(_flipObject))] private SpriteRenderer _go;
    [Title("Flip")]
    [SerializeField] private bool _flipXOnDirChange = true;
    [SerializeField] private bool _flipObject = false;
    [Title("Settings")]
    [SerializeField] private int _fps = 6;
    [SerializeField] private bool _configureWithSpriteSheet = false;
    
    
    [Title("Sprites")]
    [HideIf(nameof(_configureWithSpriteSheet))]
    [SerializeField] private Sprite[] _nSprites;
    [HideIf(nameof(_configureWithSpriteSheet))]
    [SerializeField] private Sprite[] _eSprites;
    [HideIf(nameof(_configureWithSpriteSheet))]
    [SerializeField] private Sprite[] _sSprites;
    [HideIf(nameof(_configureWithSpriteSheet))]
    [SerializeField] private Sprite[] _wSprites;
    
    //sprite sheet config
    [ShowIf(nameof(_configureWithSpriteSheet))]
    [SerializeField] private Texture2D _spriteSheet;
    [ShowIf(nameof(_configureWithSpriteSheet))]
    [SerializeField] private Vector2 _rowAndColToCutSheetBy = new (1, 6);
    [ShowIf(nameof(_configureWithSpriteSheet))]
    [SerializeField] private int[] _nSpriteIndexes;
    [ShowIf(nameof(_configureWithSpriteSheet))]
    [SerializeField] private int[] _eSpriteIndexes;
    [ShowIf(nameof(_configureWithSpriteSheet))]
    [SerializeField] private int[] _sSpriteIndexes;
    [ShowIf(nameof(_configureWithSpriteSheet))]
    [SerializeField] private int[] _wSpriteIndexes;

    //runtimee 
    private Sprite _currentIdle;
    private float _idleTime;
    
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
        if (_flipObject && _go != null)
            if (dir.x < -0.01f)
                _go.transform.localEulerAngles = new Vector3(0f, 180f, 0f);
            else if (dir.x > 0.01f)
                _go.transform.localEulerAngles = Vector3.zero;
        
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
        if (_configureWithSpriteSheet)
            return (dir.x, dir.y) switch
            {
                (_, > 0) => CollectSpritesFromSheet(_nSpriteIndexes), // north (up)
                (> 0, _) =>  CollectSpritesFromSheet(_eSpriteIndexes),  // east (right)
                (_, < 0) =>  CollectSpritesFromSheet(_sSpriteIndexes), // south (down)
                (< 0, _) =>  CollectSpritesFromSheet(_wSpriteIndexes),  // west (left)
                _ => null // idle (0, 0)
            };
        
        return (dir.x, dir.y) switch
        {
            (_, > 0) => _nSprites, // north (up)
            (> 0, _) => _eSprites,  // east (right)
            (_, < 0) => _sSprites, // south (down)
            (< 0, _) => _wSprites,  // west (left)
            _ => null // idle (0, 0)
        };
    }

    private Sprite[] CollectSpritesFromSheet(int[] desiredIndexes)
    {
        int columns = (int)_rowAndColToCutSheetBy.y;
        int rows = (int)_rowAndColToCutSheetBy.x;
        
        float cellWidth = (float)_spriteSheet.width / columns;
        float cellHeight = (float)_spriteSheet.height / rows;
    
        Sprite[] sprites = new Sprite[desiredIndexes.Length];

        for (int i = 0; i < desiredIndexes.Length; i++)
        {
            int index = desiredIndexes[i];
            int col = index % columns;
            int row = index / columns;

            float x = col * cellWidth;
            float y = _spriteSheet.height - ((row + 1) * cellHeight);

            Rect spriteRect = new (x, y, cellWidth, cellHeight);
        
            Vector2 pivot = new (0.5f, 0f);

            float targetPPU = _sr.sprite != null ? _sr.sprite.pixelsPerUnit : PIXEL_PER_UNIT;
            sprites[i] = Sprite.Create(_spriteSheet, spriteRect, pivot, targetPPU);        }

        return sprites;
    }
}
