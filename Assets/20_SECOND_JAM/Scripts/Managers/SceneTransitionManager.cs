using System;
using System.Threading;
using System.Threading.Tasks;
using DG.Tweening;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

/// <summary>
/// In charge of handling all visual scene transitions.
/// the actual transition to a scene is handled in the SceneHandler.
/// </summary>
[RequireComponent(typeof(SceneHandler))]
public class SceneTransitionManager : GenericSingleton<SceneTransitionManager>
{
    [SerializeField] private bool _fadeInOnStart = true;
    
    [Title("Fade Target")]
    [SerializeField, Required] private CanvasGroup _fadeCanvasGroup;
    [SerializeField] private GameObject _loaderIcon;

    [SerializeField] private float _defaultFadeDuration = 0.5f;
    [SerializeField] private Ease _fadeEase = Ease.InOutQuad;

    // dependencies
    private SceneHandler _sceneHandler;

    private CancellationTokenSource _fadeCts;
    private CancellationTokenSource _sceneTransitionCts;

    //status
    [ShowInInspector, ReadOnly] public bool IsFading => _fadeCts != null;
    [ShowInInspector, ReadOnly] public bool IsTransitioning => _sceneTransitionCts != null;
    private static string _previousSceneName = "";

    // public actions
    public static event Action<string> SceneLoadedFinished;
    public static event Action<string> SceneLoadedStart;

    //public 
    public static string PreviousSceneName => _previousSceneName;
    
    private async void Start()
    {
        try
        {
            _sceneHandler = GetComponent<SceneHandler>();
            CheckScene(SceneManager.GetActiveScene().name);
            
            if (!_fadeInOnStart) return;
            await FadeOut(immediate: true);
            await FadeIn();
        }
        catch (Exception e)
        {
            DebugLoggerManager.DebugLog(e, this, DebuggerType.Systems, DebuggerMessageType.Error);
        }
    }
    
    public Task LoadSceneAsync(string sceneName, float speed = 1, bool immediate = false, bool includeIcon = true, bool fadeIn= true, Action postLoadAction = null)
    {
        // make sure we are transitioning to a valid scene name
        if (sceneName.IsNullOrWhitespace())
        {
            DebugLoggerManager.DebugLog($"Invalid Scene name: {sceneName}", this, DebuggerType.Default, DebuggerMessageType.Error);
            return Task.CompletedTask;
        }

        // make sure we are not currently trying to transition to a new scene
        if (_sceneTransitionCts != null)
        {
            DebugLoggerManager.DebugLog(
                $"Already trying to transition to another scene. Did not transition to '{sceneName}'.", this,
                DebuggerType.Default, DebuggerMessageType.Warning);
            return Task.CompletedTask;
        }

        _sceneTransitionCts = new CancellationTokenSource();
        return LoadSceneRoutine(sceneName, this, speed, immediate, includeIcon, fadeIn, postLoadAction);
    }

    public async void QuitGame(float speed = 1, bool immediate = false)
    {
        try
        {
            await FadeOut(speed, immediate);
            _sceneHandler.Quit();
        }
        catch (Exception e)
        {
            DebugLoggerManager.DebugLog(e, this, DebuggerType.Systems, DebuggerMessageType.Error);
        }
    }

    private async Task LoadSceneRoutine(string sceneName, Object owner, float speed, bool immediate, bool includeIcon, bool fadeIn, Action postLoadAction)
    {
        try
        {
            _previousSceneName = SceneManager.GetActiveScene().name;
            
            SceneLoadedStart?.Invoke(sceneName);

            // fade out the scene and load the given scene
            await FadeOut(speed, immediate, includeIcon: includeIcon);
            _sceneHandler.LoadScene(sceneName);

            await Task.Yield();
            
            if (PauseUIManager.Instance.GameIsPaused)
                PauseUIManager.Instance.ResumeGame(true);
            
            Pause.UnPauseTime();
            
            // after the scene is loaded, check it for any changes
            CheckScene(sceneName);
            postLoadAction?.Invoke();
            
            if (fadeIn)
                await FadeIn(speed, immediate, includeIcon: includeIcon);

            DebugLoggerManager.DebugLog($"Finished transitioning to '{sceneName}'.", owner, DebuggerType.Systems,
                DebuggerMessageType.Warning);
        }
        finally
        {
            _sceneTransitionCts?.Dispose();
            _sceneTransitionCts = null;
        }
    }

    private void CheckScene(string sceneName)
    {
        SceneLoadedFinished?.Invoke(sceneName);
    }

    /// <param name="includeIcon">if we want to inclued the spinner loading icon or not</param>
    /// <param name="interactOverride">interactability of the screen will be automatically assigned based on fade in or out.
    /// If this parameter is assigned, it will use that instead</param>
    /// <returns></returns>
    public Task FadeIn(float speed = 1, bool immediate = false, bool includeIcon = true, bool? interactOverride = null)
        => Fade(false, speed, immediate, includeIcon, interactOverride);

    public async Task FadeOut(float speed = 1, bool immediate = false, bool includeIcon = true, bool? interactOverride = null)
    {
         await Fade(true, speed, immediate, includeIcon, interactOverride);
    }

    public async Task Fade(bool fadeOut, float speed = 1, bool immediate = false, bool includeIcon = true, bool? interactOverride = null)
    {
        if (_loaderIcon)
            _loaderIcon.SetActive(includeIcon);
        
        float targetAlpha = fadeOut ? 1f : 0f;
        float duration = immediate ? 0f : _defaultFadeDuration / Mathf.Max(speed, 0.0001f);

        // stop any fade currently running on this CanvasGroup
        _fadeCanvasGroup.DOKill();

        if (duration <= 0f)
        {
            _fadeCanvasGroup.alpha = targetAlpha;
            _fadeCanvasGroup.interactable = interactOverride ??  fadeOut;
            _fadeCanvasGroup.blocksRaycasts = interactOverride ?? fadeOut;
            return;
        }

        await _fadeCanvasGroup
            .DOFade(targetAlpha, duration)
            .SetEase(_fadeEase)
            .SetUpdate(true)
            .AsyncWaitForCompletion();
        _fadeCanvasGroup.interactable = interactOverride ?? fadeOut;
        _fadeCanvasGroup.blocksRaycasts = interactOverride ?? fadeOut;
    }
}
