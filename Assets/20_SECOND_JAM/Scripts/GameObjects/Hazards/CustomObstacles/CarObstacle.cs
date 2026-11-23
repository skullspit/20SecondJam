using FMODUnity;
using MoreMountains.Feedbacks;
using Sirenix.OdinInspector;
using UnityEngine;

[RequireComponent(typeof(DirectionSpriteAnimator))]
public class CarObstacle : LiveObstacle
{
    [SerializeField] 
    [FoldoutGroup("Setup")]
    private DirectionSpriteAnimator _dirSpriteAnimator;
    [SerializeField] 
    [FoldoutGroup("Setup")]
    private MMF_Player _feedbackPlayer;
    
    public DirectionSpriteAnimator DirSpriteAnimator => _dirSpriteAnimator;

    //audio
    [SerializeField]
    [FoldoutGroup("Audio")]
    private EventReference _carSound;
    [SerializeField]
    [FoldoutGroup("Audio")]
    private float _maxAudioPlayerDistance = 10f;

    //runtime

    protected override void Awake()
    {
        base.Awake();
        _dirSpriteAnimator = GetComponent<DirectionSpriteAnimator>();
    }

    public override void InitializeObject()
    {
        base.InitializeObject();
        _feedbackPlayer.PlayFeedbacks();
        _dirSpriteAnimator.SetDir(_moveDir.MoveDir);
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null)
            return;
        if (Vector3.Distance(player.transform.position + new Vector3(0, 0, 2f), transform.position) <= _maxAudioPlayerDistance)
            SFXManager.PlaySFX(_carSound);
    }
}
