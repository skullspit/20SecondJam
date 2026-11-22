using UnityEngine;

public class LevelButton : SimpleButton
{
    [SerializeField] private SceneField _levelToLoad;
    
    public  SceneField LevelToLoad => _levelToLoad;

    private string _levelToLoadName;

    protected override void Awake()
    {
        base.Awake();
        _levelToLoadName = LevelToLoad.SceneName;
    }

    public void SetLevelToLoad(string level) => _levelToLoadName = level;
    protected override void OnInteract()
    {
        base.OnInteract();
        SceneTransitionManager.Instance.LoadSceneAsync(_levelToLoadName, postLoadAction: PostLoadActions);
    }

    public void Interact() => OnInteract();

    protected static void  PostLoadActions()
    {
        ScreenBlurManager.Instance.UnblurScreen(0);
        Pause.UnPauseTime();
        WinLoseUIManager.Instance.Hide(immediate: true);
    }
}
