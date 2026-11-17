using System.Collections;


public abstract class UIManager<T> : GenericUIManager<T> where T : UIManager<T>
{
    public override void Show(bool immediate = false)
    {
        _cgc.SetInteractableState(_blockOverworldInteractions);
        _ = _cgc.Show(_showHideSpeed, immediate: immediate);
    }

    public override void Hide(bool immediate = false)
    {
        _cgc.SetInteractableState(false);
        _ = _cgc.Hide(_showHideSpeed, immediate: immediate);
    }
}
