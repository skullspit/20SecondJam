using UnityEngine;

public class MainMenuController : UIManager<MainMenuController>
{
    
    protected override void Awake()
    {
        base.Awake();
        if (_visibleOnAwake)
            Show();
    }
}
