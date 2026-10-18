using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField]
    private GameObject _target;

    [SerializeField]
    private float _zOffset;

    private void Update()
    {
        transform.position = new Vector3(_target.transform.position.x, transform.position.y, _target.transform.position.z + _zOffset);
    }
}
