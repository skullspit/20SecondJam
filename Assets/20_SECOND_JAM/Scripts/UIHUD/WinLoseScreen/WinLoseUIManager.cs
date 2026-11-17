using MoreMountains.Feedbacks;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

public class WinLoseUIManager : UIManager<WinLoseUIManager>
{
    [SerializeField] private DeadAlienFeedback _plorpo;
    [SerializeField] private DeadAlienFeedback _glorgo;
    [SerializeField] private DeadAlienFeedback _blorbo;
    [SerializeField] private MMF_Player _loseBanner;
    [SerializeField] private MMF_Player _winBanner;

    //runtime
    private DeadAlienFeedback _activeDeadAlien;

    protected override void Awake()
    {
        base.Awake();
        InitializeWinLose(AlienName.PLORPO);
    }

    public void InitializeWinLose(AlienName player)
    {
        _activeDeadAlien = player switch
        {
            AlienName.PLORPO => _plorpo,
            AlienName.BLORBO => _blorbo,
            AlienName.GLORGO => _glorgo,
            _ => _activeDeadAlien
        };
    }
    
    public void SetWinScreen()
    {
        _winBanner?.gameObject.SetActive(true);
        _winBanner?.PlayFeedbacks();
        _loseBanner?.gameObject.SetActive(false);
        Show();
    }

    public void SetLoseScreen()
    {
        _loseBanner?.gameObject.SetActive(true);
        _loseBanner?.PlayFeedbacks();
        _winBanner?.gameObject.SetActive(false);
        _activeDeadAlien.Show();
        Show();
    }

    public enum AlienName
    {
        GLORGO,
        PLORPO,
        BLORBO
    }

}
