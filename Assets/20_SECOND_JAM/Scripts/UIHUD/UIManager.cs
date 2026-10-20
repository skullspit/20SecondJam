using System.Collections;


public abstract class UIManager<T> : GenericUIManager<T> where T : UIManager<T>
{
    public override void Show(bool immediate = false)
    {
        _cgc.SetInteractableState(_blockOverworldInteractions);
        _ = _cgc.Show(DEFAULT_SHOW_HIDE_SPEED, immediate: immediate);
    }

    public override void Hide(bool immediate = false)
    {
        _cgc.SetInteractableState(false);
        _ = _cgc.Hide(DEFAULT_SHOW_HIDE_SPEED, immediate: immediate);
    }
}
