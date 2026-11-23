using FMODUnity;
using MoreMountains.Feedbacks;
using Sirenix.OdinInspector;
using UnityEngine;

[RequireComponent(typeof(DirectionSpriteAnimator))]
public class CarObstacle : LiveObstacle , IDirectionSpriteSwappable
{
    [SerializeField] 
    [FoldoutGroup("Setup")]
    private DirectionSpriteAnimator _dirSpriteAnimator;
    [SerializeField] 
    [FoldoutGroup("Setup")]
    private MMF_Player _feedbackPlayer;
    
    public Vector3 LastPos => _lastPos;
    public DirectionSpriteAnimator DirSpriteAnimator => _dirSpriteAnimator;

    //audio
    [SerializeField]
    [FoldoutGroup("Audio")]
    private EventReference _carSound;
    [SerializeField]
    [FoldoutGroup("Audio")]
    private float _maxAudioPlayerDistance = 10f;

    //runtime
    private Vector3 _lastPos;

    protected override void Awake()
    {
        base.Awake();
        _dirSpriteAnimator = GetComponent<DirectionSpriteAnimator>();
    }

    private void Update()
    {
        if (_initialized)
            SetDir();
    }

    public void SetDir()
    {
        Vector3 delta = transform.position - _lastPos;
        Vector2 direction = new Vector2(delta.x, delta.z).normalized;
        _dirSpriteAnimator.SetDir(direction);
        _lastPos = transform.position;
    }

    public override void InitializeObject()
    {
        base.InitializeObject();
        _feedbackPlayer.PlayFeedbacks();
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null)
            return;
        if (Vector3.Distance(player.transform.position + new Vector3(0, 0, 2f), transform.position) <= _maxAudioPlayerDistance)
        {
            SFXManager.PlaySFX(_carSound);
        }
    }
}
