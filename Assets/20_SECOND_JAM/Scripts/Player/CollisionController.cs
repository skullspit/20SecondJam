using UnityEngine;

public class CollisionController : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        other.TryGetComponent(out IInteractable interactable);
        interactable?.CollisionWithPlayer();
    }
}
