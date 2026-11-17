using UnityEngine;

public class MainMenuPlayButton : GenericButtonToggleBase
{
    [SerializeField] private LevelButton _sharedLevelButton;
    
    protected override void OnInteract()
    {
        if (_sharedLevelButton != null && _sharedLevelButton.LevelToLoad != null)
            SceneTransitionManager.Instance.LoadSceneAsync(_sharedLevelButton.LevelToLoad);
    }
}
