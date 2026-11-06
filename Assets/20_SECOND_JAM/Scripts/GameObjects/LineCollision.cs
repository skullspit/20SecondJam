using System.Collections.Generic;
using UnityEngine;

public class LineCollision : MonoBehaviour
{
    [SerializeField] private LineRenderer _lr;

    public List<GameObject> InitializeColliders()
    {
        List<GameObject> colliderGOs = new ();
        Vector3[] points = new Vector3[_lr.positionCount];
        _lr.GetPositions(points);

        float radius = _lr.widthMultiplier * 0.5f;

        for (int i = 0; i < points.Length - 1; i++)
        {
            Vector3 a = points[i];
            Vector3 b = points[i + 1];

            GameObject go = new ("collider");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = (a + b) * 0.5f;
            go.transform.localRotation = Quaternion.FromToRotation(Vector3.right, b - a);

            CapsuleCollider cap = go.AddComponent<CapsuleCollider>();
            cap.direction = 0; // X axis
            cap.radius = radius;
            cap.height = (b - a).magnitude + radius * 2f;
            cap.isTrigger = true;
            
            colliderGOs.Add(go);
        }

        return colliderGOs;
    }
}
