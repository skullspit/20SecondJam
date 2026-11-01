using UnityEngine;

public class CollisionController : MonoBehaviour
{
    [SerializeField] private bool _isPlayer = false;

    private void OnTriggerEnter(Collider other)
    {
        other.TryGetComponent(out IInteractable interactable);
        if (_isPlayer)
            interactable?.CollisionWithPlayer();
        interactable?.CollisionWithOtherObject(gameObject);
    }
}
