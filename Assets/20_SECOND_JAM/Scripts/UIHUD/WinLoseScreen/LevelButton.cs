using UnityEngine;

public class LevelButton : SimpleButton
{
    [SerializeField] private SceneField _levelToLoad;
    
    public  SceneField LevelToLoad => _levelToLoad;
    
    protected override void OnInteract()
    {
        base.OnInteract();
        SceneTransitionManager.Instance.LoadSceneAsync(_levelToLoad);
        Pause.UnPauseTime();
    }
}
