using UnityEngine;

public class ResumePauseButton : GenericButtonToggleBase
{
    protected override void OnInteract()
    {
        PauseUIManager.Instance.ResumeGame();
    }
}
