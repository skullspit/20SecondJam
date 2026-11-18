using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class HUDManager : UIManager<HUDManager>
{
    private static readonly int Color1 = Shader.PropertyToID("_Color1");
    private static readonly int Color2 = Shader.PropertyToID("_Color2");
    private const float FULL_BAR_TOLERANCE = 0.001f;
    
    [SerializeField] private Slider _hazardSlider;
    [SerializeField] private Slider _playerSlider;
    [SerializeField] private Image _hazardHandle;
    [SerializeField] private Image _playerHandle;
    [SerializeField] private Image _hazardFill;
    [SerializeField] private Image _playerFill;
    [SerializeField] private Image _goalImage;

    public override void Show(bool immediate = false)
    {
        base.Show(immediate);
        _cgc.SetInteractableState(true);
    }

    public void Initialize(Sprite hazardSprite, Gradient hazardColor, Sprite playerSprite, Gradient playerColor, Sprite goalSprite)
    {
        if (_hazardFill != null && hazardColor != null)
        {
            Material hazardMat = new (_hazardFill.material);
            hazardMat.SetColor(Color1, hazardColor.colorKeys.First().color);
            hazardMat.SetColor(Color2, hazardColor.colorKeys.Last().color);
            _hazardFill.material = hazardMat;
        }
        if (_playerFill != null && playerColor != null)
        {
            Material playerMat = new (_hazardFill.material);
            playerMat.SetColor(Color1, playerColor.colorKeys.First().color);
            playerMat.SetColor(Color2, playerColor.colorKeys.Last().color);
            _playerFill.material = playerMat;
        }
        if (_hazardHandle != null && hazardSprite != null)
            _hazardHandle.sprite = hazardSprite;
        if (_playerHandle != null && playerSprite != null)
            _playerHandle.sprite = playerSprite;

        if (goalSprite != null)
            _goalImage.sprite = goalSprite;
        
        SetSlider(0, 0);
    }

    public void SetSlider(float hazardPercent, float playerPercent)
    { 
        if (_hazardSlider.value >= _hazardSlider.maxValue - FULL_BAR_TOLERANCE)
            return;

        _hazardSlider.value = hazardPercent;
        _playerSlider.value = playerPercent;
    }
}
