using System.Collections;
using Sirenix.OdinInspector;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour , IInteractable
{
    [SerializeField]
    [FoldoutGroup("Setup")]
    private LiveObstacle[] _obstacleToSpawn;

    [SerializeField]
    [FoldoutGroup("Settings")]
    private bool _randomizedTiming = false;

    [SerializeField]
    [FoldoutGroup("Settings")]
    [MinMaxSlider(0.1f, 20, true)]
    [ShowIf(nameof(_randomizedTiming))]
    private Vector2 _minMaxRandomWaitTime = new (0.1f, 2);

    [SerializeField]
    [FoldoutGroup("Settings")]
    [HideIf(nameof(_randomizedTiming))]
    private float _waitTimeBetweenSpawns = 1f;
    
    //runtime 
    private bool _initialized = false;
    private int _currentSpawnIndex = 0;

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
        newObstacle.InitializeMovement();
    }

    public void CollisionWithPlayer() { }

    public void CollisionWithOtherObject(GameObject gameObj)
    {
        if (_initialized)
            return;
        _initialized = true;
        StartCoroutine(SpawnRoutine());
    }
}
