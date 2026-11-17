using UnityEngine;

public class MainMenuLevelSelectButton : GenericButtonToggleBase
{
    protected override void OnInteract()
    {
        MainMenuLevelSelectUIManager.Instance.Show();
    }
}
