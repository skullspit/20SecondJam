using UnityEngine;

public class PauseButton : SimpleButton
{
    protected override void OnInteract()
    {
        base.OnInteract();
        PauseUIManager.Instance.ToggleState();
    }
}
