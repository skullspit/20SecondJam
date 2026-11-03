using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.UIElements;

public class MeteorObstacle : Obstacle
{
    private const float FULL_SHADOW_ALPHA = 0.8f;
    private const float METEOR_PHASE_TRANSITION_TIME = 0.2f;

    //shadow
    [SerializeField]
    [FoldoutGroup("Shadow")]
    [Range(1f, 5)]
    private int _radius = 3;
    [SerializeField] 
    [FoldoutGroup("Shadow")]
    private GameObject _shadowTile;   
    [SerializeField] 
    [FoldoutGroup("Shadow")]
    private float _shadowFadeTime = 2f;
    
    //meteor parts
    [SerializeField] 
    [FoldoutGroup("Meteor Parts")]
    private Obstacle _meteor;
    [SerializeField] 
    [FoldoutGroup("Meteor Parts")]
    private float _meteorDropTime = 2f;
    [SerializeField] 
    [FoldoutGroup("Meteor Parts")]
    private GameObject _impactFrame;   
    [SerializeField] 
    [FoldoutGroup("Meteor Parts")]
    private GameObject _idleFrame;
    
    [SerializeField] 
    [FoldoutGroup("Meteor Parts")]
    private GameObject _meteorParts;
    
    [SerializeField]
    [FoldoutGroup("Debug")]
    private bool _drawDetectionRange = true;

    //runtime
    private readonly List<SpriteRenderer> _shadowTiles = new();
    private readonly List<StaticObstacle> _shadowTileObstacle = new();

    private void Start()
    {
        InitializeShadow();
        InitializeActiveMeteor();

        int diameter = _radius * 2 + 1;
        ((BoxCollider)_collider).size = new Vector3(diameter, 1, diameter);
    }

    private void InitializeShadow()
    {
        HashSet<Vector3> uniquePositions = CalculateJeskoCirclePositions(_radius);

        Vector3 origin = transform.position;
        foreach (Vector3 offset in uniquePositions)
        {
            GameObject newTile = Instantiate(_shadowTile, gameObject.transform, true);
            newTile.transform.position = offset + origin;
            newTile.gameObject.SetActive(true);
            if (newTile.TryGetComponent(out SpriteRenderer sr))
                _shadowTiles.Add(sr);
            if (newTile.TryGetComponent(out StaticObstacle so))
                _shadowTileObstacle.Add(so);
        }
        SetShadowTileAlpha(0);
        ToggleShadowTileCollider();
    }

    private void InitializeActiveMeteor()
    {
        _meteor.gameObject.SetActive(false);
        _impactFrame.SetActive(false);
        _idleFrame.SetActive(false);
        
        Vector3 scale = new (_radius, _radius, _radius);
        _meteor.transform.localScale = scale;
        _impactFrame.transform.localScale = scale;
        _idleFrame.transform.localScale = scale;

        Obstacle[] meteorParts = _meteorParts.GetComponentsInChildren<Obstacle>();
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
        _shadowTiles.ForEach(i => 
            shadowFadeSequence.Insert(0, i.DOFade(FULL_SHADOW_ALPHA, _shadowFadeTime).SetEase(Ease.InQuad)));
        yield return shadowFadeSequence.WaitForCompletion();
    }

    private IEnumerator DropMeteorOnGroundRoutine()
    {
        _meteor.gameObject.SetActive(true);
        yield return _meteor.transform.DOMove(transform.position, _meteorDropTime).SetEase(Ease.InQuad);
        yield return new WaitForSeconds(METEOR_PHASE_TRANSITION_TIME);
    }

    private IEnumerator CreateImpactRoutine()
    {
        _meteor.gameObject.SetActive(false);
        _impactFrame.SetActive(true);
        yield return new WaitForSeconds(METEOR_PHASE_TRANSITION_TIME);
    }

    private IEnumerator SpawnMiniMeteorsRoutine()
    {
        ToggleShadowTileCollider();
        _impactFrame.SetActive(false);
        _idleFrame.SetActive(true);
        _meteor.SetDamagingState(false);
        _meteorParts.SetActive(true);
        yield return null;
    }
    
    private void SetShadowTileAlpha(float alpha) => _shadowTiles.ForEach(i => i.color = new Color(i.color.r, i.color.g, i.color.b, alpha));
    private void ToggleShadowTileCollider() => _shadowTileObstacle.ForEach(i => i.ToggleCollider());

    private void OnDrawGizmos()
    {
        if (!_drawDetectionRange)
            return;
        HashSet<Vector3> uniquePositions = CalculateJeskoCirclePositions(_radius);

        Gizmos.color = new Color(0f, 1f, 1f, 0.2f);
        Vector3 origin = transform.position;

        foreach (Vector3 offset in uniquePositions)
            Gizmos.DrawCube(origin + offset, new Vector3(1, 0.1f, 1));
    }

    public override void CollisionWithPlayerDetection()
    {
        if (_initialized)
            return;
        _initialized = true;
        DropMeteor();
    }

    #region draw circle algorithm
    private HashSet<Vector3> CalculateJeskoCirclePositions(int radius)
    {
        HashSet<Vector3> positions = new ();

        int x = radius;
        int y = 0;
        int edgeTracker  = radius / 16; // t1

        while (x >= y)
        {
            //add the filled in lines vertically and horizontally 
            AddHorizontalLine(positions, -x, x, y);
            AddHorizontalLine(positions, -x, x, -y);
            AddVerticalLine(positions, y, -x, x);
            AddVerticalLine(positions, -y, -x, x);

            //calculate the next position
            y++; //move up onw
            edgeTracker  += y;
            int boundaryCheck  = edgeTracker  - x; // t2

            if (boundaryCheck  >= 0) //check if we went outside the circle bounds
            {
                //if we went outside, go inwards by one 
                edgeTracker = boundaryCheck;
                x--;
            }
        }

        return positions;
    }

    private void AddHorizontalLine(HashSet<Vector3> set, int startX, int endX, int z)
    {
        for (int i = startX; i <= endX; i++)
            set.Add(new Vector3(i, 0, z));
    }

    private void AddVerticalLine(HashSet<Vector3> set, int x, int startZ, int endZ)
    {
        for (int i = startZ; i <= endZ; i++)
            set.Add(new Vector3(x, 0, i));
    }
    #endregion
}
