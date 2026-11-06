using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class LiveWireAndPuddle : Obstacle
{
    [SerializeField, FoldoutGroup("Setup")]
    private LineCollision _lineColliderSetup;

    [SerializeField, FoldoutGroup("Setup")]
    private GameObject _liveWireGO;
    
    //runtime 
    private readonly List<BasicDamageStaticObstacle> _obstacleColliders = new();

    protected override void Awake()
    {
        base.Awake();
        List<GameObject> colliders = _lineColliderSetup.InitializeColliders();
        colliders.ForEach(i => _obstacleColliders.Add(i.AddComponent<BasicDamageStaticObstacle>()));
    }
    private void SetLiveWire(bool enable) => _liveWireGO.SetActive(enable);

}
