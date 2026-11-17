using DG.Tweening;
using MoreMountains.Feedbacks;
using Sirenix.Utilities;
using UnityEngine;

public class WinLoseUIManager : UIManager<WinLoseUIManager>
{
    [SerializeField] private DeadAlienFeedback[] _alienFeedbacks;
    [SerializeField] private MMF_Player _loseBanner;
    [SerializeField] private MMF_Player _winBanner;

    //runtime
    private DeadAlienFeedback _activeDeadAlien;

    public void InitializeWinLose(AlienName player)
    {
        _activeDeadAlien = player switch
        {
            AlienName.PLORPO => _alienFeedbacks[0],
            AlienName.BLORBO => _alienFeedbacks[1],
            AlienName.GLORGO => _alienFeedbacks[2],
            _ => _activeDeadAlien
        };
    }
    
    public void SetWinScreen()
    {
        _winBanner?.gameObject.SetActive(true);
        _winBanner?.PlayFeedbacks();
        _loseBanner?.gameObject.SetActive(false);
        _activeDeadAlien.Hide(true);
        ShowAlienDeath();
        Show();
        ScreenBlurManager.Instance.BlurScreen();
        DOVirtual.DelayedCall(0.05f, Pause.PauseTime, ignoreTimeScale: true);
    }

    public void SetLoseScreen()
    {
        _loseBanner?.gameObject.SetActive(true);
        DOVirtual.DelayedCall(0.05f, _loseBanner.PlayFeedbacks, ignoreTimeScale: true);
        _winBanner?.gameObject.SetActive(false);
        ShowAlienDeath(_activeDeadAlien);
        Show();
        ScreenBlurManager.Instance.BlurScreen();
        DOVirtual.DelayedCall(0.05f, Pause.PauseTime, ignoreTimeScale: true);
    }

    private void ShowAlienDeath(DeadAlienFeedback active = null) => _alienFeedbacks.ForEach(i =>
    {
        if (i != null && i == active)
            i.Show();
        else
            i.Hide(true);
    });

    public enum AlienName
    {
        GLORGO,
        PLORPO,
        BLORBO
    }

}
