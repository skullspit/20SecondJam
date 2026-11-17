using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ScreenBlurManager : GenericSingleton<ScreenBlurManager>
{
    private const float DEFAULT_TRANSITION_SPEED = 0.3f;
    
    [SerializeField] private Volume _volume;
    [SerializeField] private float _targetBlur = 50f;
    
    //runtime
    private DepthOfField _dof;
    private Tween _tween;

    protected override void Awake()
    {
        base.Awake();
        if (!_volume.profile.TryGet(out _dof)) 
            return;
        _dof.focalLength.overrideState = true;
        UnblurScreen(0);
    }

    public void BlurScreen(float duration = DEFAULT_TRANSITION_SPEED)
    {
        DOTween.Kill(_tween);
        _tween = DOTween.To(
            () => _dof.focalLength.value,
            x => _dof.focalLength.value = x,
            _targetBlur,
            duration
        ).SetUpdate(true)
            .SetEase(Ease.InOutQuad);
    }

    public void UnblurScreen(float duration = DEFAULT_TRANSITION_SPEED)
    {
        DOTween.Kill(_tween);
        _tween = DOTween.To(
            () => _dof.focalLength.value,
            x => _dof.focalLength.value = x,
            0,
            duration
        ).SetUpdate(true)
            .SetEase(Ease.InOutQuad);
    }
}
