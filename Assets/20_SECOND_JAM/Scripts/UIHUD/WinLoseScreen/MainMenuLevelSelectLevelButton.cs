using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.EventSystems;

public class MainMenuLevelSelectLevelButton : LevelButton, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Sprite _foodItem;
    [SerializeField] private MMF_Player _icon;

    protected override void Awake()
    {
        base.Awake();
        _icon.gameObject.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        MainMenuLevelSelectUIManager.Instance.SwitchFoodItem(_foodItem);
        _icon.gameObject.SetActive(true);
        _icon.PlayFeedbacks();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _icon.gameObject.SetActive(false);
    }
}
