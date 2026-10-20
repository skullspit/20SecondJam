using UnityEngine;

public class QuitButton : SimpleButton
{
    protected override void OnInteract()
    {
        base.OnInteract();
        SceneTransitionManager.Instance.QuitGame();
    }
}
