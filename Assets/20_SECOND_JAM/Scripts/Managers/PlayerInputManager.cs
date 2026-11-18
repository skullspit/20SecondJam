using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerInputManager : MonoBehaviour
{
    [SerializeField] private InputActionReference _pauseAction;

    private void OnEnable()
    {
        if (_pauseAction == null) return;
        _pauseAction.action.Enable();
        _pauseAction.action.performed += OnPauseAction;
    }

    private void OnDisable()
    {
        if (_pauseAction == null) return;
        _pauseAction.action.Disable();
        _pauseAction.action.performed -= OnPauseAction;
    }
    
    private void OnPauseAction(InputAction.CallbackContext context)
    { 
        if (SceneManager.GetActiveScene().name != GenericUIManagerBase.MAIN_MENU_SCENE_NAME)
            PauseUIManager.Instance.ToggleState();
    } 
}
