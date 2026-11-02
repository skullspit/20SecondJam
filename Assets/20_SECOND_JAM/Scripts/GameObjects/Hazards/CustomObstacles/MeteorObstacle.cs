using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class MeteorObstacle : Obstacle
{
    [SerializeField]
    [FoldoutGroup("Shadow")]
    [Range(1f, 5)]
    private int _radius = 3;
    [SerializeField] 
    [FoldoutGroup("Shadow")]
    private SpriteRenderer _shadowObj;
    [SerializeField] 
    [FoldoutGroup("Shadow")]
    private Material _shadowMat;
    
    [SerializeField]
    [FoldoutGroup("Debug")]
    private bool _drawDetectionRange = true;

    //runtime
    private Material _shadowMatInst;

    private void Start()
    {
        InitializeShadow();
    }

    private void InitializeShadow()
    {
        _shadowMatInst = new Material(_shadowMat);
        _shadowMatInst.SetFloat("_alpha", 1);
        _shadowObj.material = _shadowMatInst;
        float diameter = _radius * 2 + 1;
        _shadowObj.transform.localScale = new Vector3(diameter, diameter, diameter);
    }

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
}
