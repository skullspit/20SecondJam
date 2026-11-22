using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerInputManager : MonoBehaviour
{
    [SerializeField] private InputActionReference _pauseAction;
    [SerializeField] private InputActionReference _retryButton;

    private void OnEnable()
    {
        if (_pauseAction == null) return;
        _pauseAction.action.Enable();
        _retryButton.action.Enable();
        _pauseAction.action.performed += OnPauseAction;
        _retryButton.action.performed += OnRetryAction;
    }

    private void OnDisable()
    {
        if (_pauseAction == null) return;
        _pauseAction.action.Disable();
        _retryButton.action.Disable();
        _pauseAction.action.performed -= OnPauseAction;
        _retryButton.action.performed -= OnRetryAction;
    }
    
    private void OnPauseAction(InputAction.CallbackContext context)
    { 
        if (SceneManager.GetActiveScene().name != GenericUIManagerBase.MAIN_MENU_SCENE_NAME)
            PauseUIManager.Instance.ToggleState();
    }

    private void OnRetryAction(InputAction.CallbackContext context)
    {
        ResetLevelButton.ResetLevel();
    }
}
