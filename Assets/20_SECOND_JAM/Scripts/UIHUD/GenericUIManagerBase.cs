using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CanvasGroup))]
public abstract class GenericUIManagerBase : MonoBehaviour
{
    private const string MAIN_MENU_SCENE_NAME = "MainMenu";

    protected const float DEFAULT_SHOW_HIDE_SPEED = 0.5f;

    [SerializeField] protected bool _showHideSpeedOverride = false;
    [SerializeField, ShowIf(nameof(_showHideSpeedOverride))] protected float _showHideSpeedOverrideVal = 0.5f;
    [SerializeField] protected bool _visibleOnAwake = false;

    [SerializeField, Tooltip("on show, it will block any overworld interactions")]
    protected bool _blockOverworldInteractions = false;

    public bool VisibleOnAwake => _visibleOnAwake;
    protected float _showHideSpeed => _showHideSpeedOverride ? _showHideSpeedOverrideVal : DEFAULT_SHOW_HIDE_SPEED;
    
    protected CanvasGroupController _cgc;
    public bool IsVisible => _cgc.IsVisible;

    protected virtual void Awake()
    {
        _cgc = new CanvasGroupController(GetComponent<CanvasGroup>());
        _cgc.SetInteractableState(false);

        if (SceneManager.GetActiveScene().name != MAIN_MENU_SCENE_NAME && _visibleOnAwake)
            _ = _cgc.Show(_showHideSpeed);
        else
            _ = _cgc.Hide(immediate: true);
    }


    public abstract void Show(bool immediate = false);
    public abstract void Hide(bool immediate = false);
}

public abstract class GenericUIManager<T> : GenericUIManagerBase where T : GenericUIManager<T>
{
    public static T Instance { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        Instance = this as T;
    }
}
