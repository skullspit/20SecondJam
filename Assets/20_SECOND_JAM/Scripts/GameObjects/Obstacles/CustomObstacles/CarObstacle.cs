using MoreMountains.Feedbacks;
using Sirenix.OdinInspector;
using UnityEngine;

[RequireComponent(typeof(DirectionSpriteAnimator))]
public class CarObstacle : LiveObstacle
{
    [SerializeField, FoldoutGroup("Setup")] 
    private MMF_Player _feedbackPlayer;
    [SerializeField, FoldoutGroup("Setup"), InlineEditor] 
    protected CarSettingsSO _carSettings;
    
    protected override LiveObstacleSettingSO _liveData => _carSettings;
    private DirectionSpriteAnimator _dirSpriteAnimator;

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
        PlayAudio();
    }
}
