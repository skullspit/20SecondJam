using System.Collections;
using Sirenix.OdinInspector;
using UnityEngine;

public class ObstacleSpawner : Obstacle
{
    [SerializeField]
    [FoldoutGroup("Setup")]
    private LiveObstacle[] _obstacleToSpawn;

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
    
    //runtime 
    private bool _initialized = false;
    private int _currentSpawnIndex = 0;
    private Coroutine _spawnRoutine;


    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            SpawnObject(_obstacleToSpawn[_currentSpawnIndex]);
            _currentSpawnIndex = (++_currentSpawnIndex % _obstacleToSpawn.Length + _obstacleToSpawn.Length) % _obstacleToSpawn.Length;
            
            yield return new WaitForSeconds(GetWaitTime());
        }
    }

    private float GetWaitTime() => _randomizedTiming ? Random.Range(_minMaxRandomWaitTime.x, _minMaxRandomWaitTime.y) : _waitTimeBetweenSpawns;
    
    private void SpawnObject(LiveObstacle obstacle)
    {
        LiveObstacle newObstacle = Instantiate(obstacle);
        newObstacle.transform.position = transform.position;
        if (_overrideDirection)
            newObstacle.OverrideMoveDir(_dirOverride);
        newObstacle.InitializeObject();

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
