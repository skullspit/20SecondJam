using System.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

public class CanvasGroupController
{
    private CanvasGroup _rootCG;
    public bool IsVisible => _rootCG.alpha != 0;

    public CanvasGroupController(CanvasGroup rootCG)
    {
        _rootCG = rootCG;
    }
    public async Task Show(float speed = 1, bool immediate = false)
    {
        _rootCG.DOKill();
        await _rootCG.DOFade(1f, immediate ? 0f : speed).SetUpdate(true).AsyncWaitForCompletion();
    }
    public async Task Hide(float speed = 1, bool immediate = false)
    {
        _rootCG.DOKill();
        await _rootCG.DOFade(0f, immediate ? 0f : speed).SetUpdate(true).AsyncWaitForCompletion();
    }
    public void SetInteractableState(bool active)
    {
        _rootCG.interactable = active;
        _rootCG.blocksRaycasts = active;
    }

}
