using System.Collections;
using System.Collections.Generic;
using MoreMountains.Tools;
using Sirenix.OdinInspector;
using UnityEngine;

[RequireComponent(typeof(MMSimpleObjectPooler))]
public class ObstacleSpawner : Obstacle
{
    //spawn settings
    [SerializeField]
    [FoldoutGroup("Spawn Settings")]
    private bool _randomizedTiming = false;

    [SerializeField]
    [FoldoutGroup("Spawn Settings")]
    [MinMaxSlider(0.1f, 20, true)]
    [ShowIf(nameof(_randomizedTiming))]
    private Vector2 _minMaxRandomWaitTime = new (0.1f, 2);

    [SerializeField]
    [FoldoutGroup("Spawn Settings")]
    [HideIf(nameof(_randomizedTiming))]
    private float _waitTimeBetweenSpawns = 1f;

    //obstacle settings
    [SerializeField]
    [FoldoutGroup("Obstacle Settings")]
    private bool _overrideDirection = true;
    
    [SerializeField]
    [FoldoutGroup("Obstacle Settings")]
    [HideLabel]
    private LiveObstacle.MoveDirection _dirOverride;
    
    [SerializeField] protected LiveObstacleSettingSO _liveObstacleSetting;
    protected override ObstacleSettingsSO _baseData => _liveObstacleSetting;
    //runtime 
    private Coroutine _spawnRoutine;
    private MMObjectPooler _pool;
    private readonly Dictionary<GameObject, LiveObstacle> _obstacleCache = new Dictionary<GameObject, LiveObstacle>();

    protected override void Awake()
    {
        base.Awake();
        _pool = GetComponent<MMSimpleObjectPooler>();
    }

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            SpawnObject();
            yield return new WaitForSeconds(GetWaitTime());
        }
    }

    private float GetWaitTime() => _randomizedTiming ? Random.Range(_minMaxRandomWaitTime.x, _minMaxRandomWaitTime.y) : _waitTimeBetweenSpawns;
    
    private void SpawnObject()
    {
        GameObject newObstacleObj = _pool.GetPooledGameObject();
        if (newObstacleObj == null) return;

        if (!_obstacleCache.TryGetValue(newObstacleObj, out LiveObstacle obstacle))
        {
            obstacle = newObstacleObj.GetComponent<LiveObstacle>();
            _obstacleCache.Add(newObstacleObj, obstacle);
        }
        obstacle.transform.position = transform.position;
        obstacle.gameObject.SetActive(true);
        if (_overrideDirection)
            obstacle.OverrideMoveDir(_dirOverride);
        obstacle.InitializeObject();
    }
    
    private void StartSpawn()
    {
        if (_spawnRoutine != null)
            return;
        _spawnRoutine = StartCoroutine(SpawnRoutine());
    }
    
    public override void InitializeObject()
    {
        base.InitializeObject();
        StartSpawn();
    }
    
}
