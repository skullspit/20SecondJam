using System.Collections;
using DG.Tweening;
using FMODUnity;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using UnityEngine;

public class MeteorObstacle : Obstacle
{
    [SerializeField, FoldoutGroup("Setup"), InlineEditor] 
    protected MeteorSettingsSO _meteorSettings;
    protected override ObstacleSettingsSO _baseData => _meteorSettings;
    
    [SerializeField, FoldoutGroup("Settings")] 
    [Range(1f, 5)]
    private int _radius = 3;
    [SerializeField, FoldoutGroup("Settings")] 
    private float _shadowFadeTime = 2f;
    [SerializeField, FoldoutGroup("Settings")] 
    private float _meteorDropTime = 2f;
    
    //meteor parts
    [SerializeField, FoldoutGroup("Meteor Parts")] 
    private BasicDamageStaticObstacle _shadow;   
    [SerializeField, FoldoutGroup("Meteor Parts")] 
    private Obstacle _meteor;
    [SerializeField, FoldoutGroup("Meteor Parts")] 
    private GameObject _impactFrame;   
    [SerializeField, FoldoutGroup("Meteor Parts")] 
    private GameObject _idleFrame;
    [SerializeField, FoldoutGroup("Meteor Parts")] 
    private GameObject _miniMeteorParts;
    
    [SerializeField, FoldoutGroup("Debug")] 
    private bool _drawDetectionRange = true;

    private int _diameter =>  _meteorSettings ? _meteorSettings.Radius * 2 : MeteorSettingsSO.DEFAULT_RADIUS;
    
    //audio
    [SerializeField]
    [FoldoutGroup("Audio")]
    private EventReference _meteorSound;
    
    //runtime
    private SpriteRenderer _shadowSR;

    protected override void Awake()
    {
        base.Awake();
        InitializeShadow();
        InitializeActiveMeteor();

        ((BoxCollider)_collider).size = new Vector3(_diameter, 1, _diameter);
    }
    
    private void InitializeShadow()
    {
        _shadow.gameObject.SetActive(true);
        _shadowSR = _shadow.GetComponentInChildren<SpriteRenderer>();
        SetShadowAlpha(0);
        ToggleShadowTileCollider(false);
    }

    private void InitializeActiveMeteor()
    {
        _meteor.gameObject.SetActive(false);
        _impactFrame.SetActive(false);
        _idleFrame.SetActive(false);
        _miniMeteorParts.SetActive(false);
        
        Vector3 scale = new (_meteorSettings.Radius, _meteorSettings.Radius, _meteorSettings.Radius);
        _meteor.transform.localScale = scale;
        _impactFrame.transform.localScale = scale;
        _idleFrame.transform.localScale = scale;
        _shadow.gameObject.transform.localScale = scale;

        Obstacle[] meteorParts = _miniMeteorParts.GetComponentsInChildren<Obstacle>();
        meteorParts.ForEach(i => i.transform.localScale = scale);
    }

    [Button]
    private void DropMeteor() => StartCoroutine(DropMeteorRoutine());
    
    private IEnumerator DropMeteorRoutine()
    {
        yield return DropMeteorShadowRoutine();
        yield return DropMeteorOnGroundRoutine();
        yield return CreateImpactRoutine();
        yield return SpawnMiniMeteorsRoutine();
    }

    private IEnumerator DropMeteorShadowRoutine()
    {
        Sequence shadowFadeSequence = DOTween.Sequence();
        shadowFadeSequence.Insert(0, _shadowSR.DOFade(MeteorSettingsSO.FULL_SHADOW_ALPHA, _meteorSettings.ShadowFadeTime).SetEase(Ease.InQuad));
        yield return shadowFadeSequence.WaitForCompletion();
    }

    private IEnumerator DropMeteorOnGroundRoutine()
    {
        _meteor.gameObject.SetActive(true);
        yield return _meteor.transform.DOMove(transform.position, _meteorSettings.MeteorDropTime).SetEase(Ease.InQuad);
        yield return new WaitForSeconds(MeteorSettingsSO.METEOR_PHASE_TRANSITION_TIME);
    }

    private IEnumerator CreateImpactRoutine()
    {
        PlayAudio();
        ToggleShadowTileCollider(true);
        _meteor.gameObject.SetActive(false);
        _impactFrame.SetActive(true);
        yield return new WaitForSeconds(MeteorSettingsSO.METEOR_PHASE_TRANSITION_TIME);
    }

    private IEnumerator SpawnMiniMeteorsRoutine()
    {
        ToggleShadowTileCollider(false);
        _impactFrame.SetActive(false);
        _idleFrame.SetActive(true);
        _meteor.SetDamagingState(false);
        _miniMeteorParts.SetActive(true);
        yield return null;
    }
    
    private void SetShadowAlpha(float alpha) => _shadowSR.color = new Color(_shadowSR.color.r, _shadowSR.color.g, _shadowSR.color.b, alpha);
    private void ToggleShadowTileCollider(bool enable) => _shadow.SetDamagingState(enable);

    public override void InitializeObject()
    {
        base.InitializeObject();
        DropMeteor();
    }

    private void OnDrawGizmos()
    {
        if (!_drawDetectionRange)
            return;
        Gizmos.color = new Color(0f, 1f, 1f, 0.2f);
        Gizmos.DrawSphere(transform.position, _meteorSettings.Radius);
    }
}
