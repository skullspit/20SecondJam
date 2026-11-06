using UnityEngine;

public class LineRendererSyncer : MonoBehaviour
{
    [SerializeField] private LineRenderer _primary;
    [SerializeField] private LineRenderer[] _others;

    private void Awake()
    {
        SyncLines();
    }
    
    private void SyncLines()
    {
        int count = _primary.positionCount;
        Vector3[] points = new Vector3[count];
        _primary.GetPositions(points);

        foreach (LineRenderer lr in _others)
        {
            lr.positionCount = count;
            lr.SetPositions(points);
        }
    }
}
