using UnityEngine;

public class CollisionController : MonoBehaviour
{
    [SerializeField] private bool _isPlayer = false;

    private void OnTriggerStay(Collider other)
    {
        if (!other.TryGetComponent(out IInteractable interactable)) 
            return;
        if (_isPlayer)
            interactable.CollisionWithPlayer();
        interactable.CollisionWithOtherObject(gameObject);
    }
}
