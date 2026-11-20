using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using FMODUnity;

[RequireComponent(typeof(DirectionSpriteSettings))]
public class CarObstacle : LiveObstacle , IDirectionSpriteSwappable
{
    [SerializeField] 
    [FoldoutGroup("Setup")]
    private DirectionSpriteSettings _dirSpriteSettings;
    
    public Vector3 LastPos => _lastPos;
    public DirectionSpriteSettings DirSpriteSettings => _dirSpriteSettings;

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
        _dirSpriteSettings = GetComponent<DirectionSpriteSettings>();
    }

    private void Start()
    {
        if (GameObject.FindWithTag("Player") != null)
        {
            if (Vector3.Distance(GameObject.FindWithTag("Player").transform.position + new Vector3(0, 0, 2f), transform.position) <= _maxAudioPlayerDistance)
            {
                SFXManager.PlaySFX(_carSound);
            }
        }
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
        _dirSpriteSettings.SetDir(direction);
        _lastPos = transform.position;
    }
}
