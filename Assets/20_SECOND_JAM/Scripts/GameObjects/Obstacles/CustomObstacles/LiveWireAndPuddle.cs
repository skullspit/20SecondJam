using System.Collections;
using System.Collections.Generic;
using FMODUnity;
using Sirenix.OdinInspector;
using UnityEngine;

public class LiveWireAndPuddle : Obstacle
{
    //setup
    [SerializeField, FoldoutGroup("Setup")]
    private LineCollision _lineColliderSetup;

    [SerializeField, FoldoutGroup("Setup")]
    private GameObject _liveWireGO;

    [SerializeField, FoldoutGroup("Setup")]
    private Obstacle _puddle;
    
    [SerializeField, FoldoutGroup("Setup")]
    private SpriteRenderer _puddleSR;
    
    //audio
    [SerializeField]
    [FoldoutGroup("Audio")]
    private EventReference _livewireSound;
    [SerializeField]
    [FoldoutGroup("Audio")]
    private float _maxAudioPlayerDistance = 10f;
    
    [SerializeField, FoldoutGroup("Setup"), InlineEditor] 
    protected LiveWireAndPuddleSettingsSO _liveWireSettings;
    protected override ObstacleSettingsSO _baseData => _liveWireSettings;
    
    //runtime 
    private readonly List<BasicDamageStaticObstacle> _obstacleColliders = new();
    private int _currentWaitTimeIndex = 0;
    private Coroutine _liveWireCoroutine;
    private Material _baseMat;

    protected override void Awake()
    {
        base.Awake();
        List<GameObject> colliders = _lineColliderSetup.InitializeColliders();
        colliders.ForEach(i => _obstacleColliders.Add(i.AddComponent<BasicDamageStaticObstacle>()));
        SetLiveWire(false);
        _baseMat = _puddleSR.material;
        _puddle.SetDamagingState(false);
    }
    
    private void SetLiveWire(bool enable) => _liveWireGO.SetActive(enable);

    private void SetLivePuddle(bool enable)
    {
        _puddleSR.material = enable ? _liveWireSettings.LivePuddleMat : _baseMat;
        _puddle.SetDamagingState(enable);
    }
    
    private IEnumerator LiveWireRoutine()
    {
        while (true)
        {
            bool live = _liveWireSettings._flickerPattern[_currentWaitTimeIndex].Live;
            SetLiveWire(live);
            PlayAudio();
            SetLivePuddle(live);
            yield return new WaitForSeconds(_liveWireSettings._flickerPattern[_currentWaitTimeIndex].Duration);
            _currentWaitTimeIndex = (++_currentWaitTimeIndex % _liveWireSettings._flickerPattern.Length + _liveWireSettings._flickerPattern.Length) % _liveWireSettings._flickerPattern.Length;
        }
    }
    
    private void StartFlicker()
    {
        if (_liveWireCoroutine != null)
            return;
        _liveWireCoroutine = StartCoroutine(LiveWireRoutine());
    }
    
    public override void InitializeObject()
    {
        base.InitializeObject();
        StartFlicker();
    }


}
