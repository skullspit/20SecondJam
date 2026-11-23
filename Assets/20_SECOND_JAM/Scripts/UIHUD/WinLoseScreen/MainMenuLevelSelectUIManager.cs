using UnityEngine;
using UnityEngine.UI;

public class MainMenuLevelSelectUIManager: UIManager<MainMenuLevelSelectUIManager>
{
    [SerializeField] private Image _foodItem;
    public void SwitchFoodItem(Sprite sprite)
    {
        if (_foodItem != null) 
            _foodItem.sprite = sprite;
    }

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
