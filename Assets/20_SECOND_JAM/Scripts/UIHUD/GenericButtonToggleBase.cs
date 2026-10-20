using UnityEngine;
using UnityEngine.UI;

public abstract class GenericButtonToggleBase : MonoBehaviour
{
    [SerializeField]
    // protected AudioEventSO _onClickSound;
    protected Button _button;
    protected Toggle _toggle;

    protected virtual void Awake()
    {
        if (_button == null)
            _button = GetComponent<Button>();
        _toggle = GetComponent<Toggle>();

        if (_button == null && _toggle == null)
            Debug.LogError($"{nameof(GenericButtonToggleBase)} requires either a Button or a Toggle.", this);
    }

    private void OnEnable()
    {
        if (_button != null)
            _button.onClick.AddListener(OnInteract);

        if (_toggle != null)
            _toggle.onValueChanged.AddListener(OnToggleChanged);
    }

    private void OnDisable()
    {
        if (_button != null)
            _button.onClick.RemoveListener(OnInteract);

        if (_toggle != null)
            _toggle.onValueChanged.RemoveListener(OnToggleChanged);
    }

    protected abstract void OnInteract();

    private void OnToggleChanged(bool isOn) => OnInteract();
}
