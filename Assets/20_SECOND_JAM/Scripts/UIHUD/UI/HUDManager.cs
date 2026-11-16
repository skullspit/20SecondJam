using UnityEngine;
using UnityEngine.UI;

public class HUDManager : UIManager<HUDManager>
{
    private const float FULL_BAR_TOLERANCE = 0.001f;
    
    [SerializeField] private Slider _hazardSlider;
    [SerializeField] private Slider _playerSlider;
    [SerializeField] private Image _hazardHandle;
    [SerializeField] private Image _playerHandle;
    [SerializeField] private Image _hazardFill;
    [SerializeField] private Image _playerFill;
    
    //rruntime 
    private Gradient _hazardGradient;
    private Gradient _playerGradient;


    public void Initialize(Sprite hazardSprite, Gradient hazardColor, Sprite playerSprite, Gradient playerColor)
    {
        if (_hazardFill != null && hazardColor != null)
            _hazardGradient = hazardColor;
        if (_playerFill != null && playerColor != null)
            _playerGradient = playerColor;
        if (_hazardHandle != null && hazardSprite != null)
            _hazardHandle.sprite = hazardSprite;
        if (_playerHandle != null && playerSprite != null)
            _playerHandle.sprite = playerSprite;
        
        SetSlider(0, 0);
    }

    public void SetSlider(float hazardPercent, float playerPercent)
    { 
        if (_hazardSlider.value >= _hazardSlider.maxValue - FULL_BAR_TOLERANCE)
            return;

        _hazardSlider.value = hazardPercent;
        _playerSlider.value = playerPercent;
        
        hazardPercent = Mathf.Clamp01(hazardPercent);
        playerPercent = Mathf.Clamp01(playerPercent);
        _hazardFill.fillAmount = hazardPercent;
        _playerFill.fillAmount = playerPercent;
        
        if (_hazardGradient != null)
            _hazardFill.color = _hazardGradient.Evaluate(hazardPercent);
        if (_playerGradient != null)
            _playerFill.color = _playerGradient.Evaluate(playerPercent);
    }
}
