using UnityEngine;

public class LevelButton : SimpleButton
{
    protected override void OnInteract()
    {
        base.OnInteract();
        DebugLoggerManager.DebugLog("test", this);
    }
}
