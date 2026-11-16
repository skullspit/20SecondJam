using UnityEngine;
using UnityEngine.UI;

public class HUDManager : UIManager<HUDManager>
{
    [SerializeField] private Slider _slider;
    [SerializeField] private Image _sliderHandle;
    [SerializeField] private Image _fillImage;


    public void Initialize(Sprite sprite, Color color)
    {
        if (_fillImage != null && color != default)
            _fillImage.color = color;
        if (_sliderHandle != null && sprite != null)
            _sliderHandle.sprite = sprite;
        _slider.value = _slider.minValue;
    }

    public void SetSlider(float percent) => _slider.value = percent;
}
