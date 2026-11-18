using UnityEngine;

public class MainMenuLevelSelectUIManager: UIManager<MainMenuLevelSelectUIManager>
{
    public override void Show(bool immediate = false)
    {
        base.Show(immediate);
        ScreenBlurManager.Instance.BlurScreen();
    }

    public override void Hide(bool immediate = false)
    {
        base.Hide(immediate);
        ScreenBlurManager.Instance.UnblurScreen();
    }
}
