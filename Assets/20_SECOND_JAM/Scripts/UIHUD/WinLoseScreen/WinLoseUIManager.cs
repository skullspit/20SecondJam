using DG.Tweening;
using MoreMountains.Feedbacks;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinLoseUIManager : UIManager<WinLoseUIManager>
{
    [SerializeField] private DeadAlienFeedback[] _alienFeedbacks;
    [SerializeField] private SceneField _finalLevel;
    [SerializeField] private TextMeshProUGUI _nextLevelButtonText;
    [SerializeField] private string _finishGameButtonText = "Take off!";
    
    [Title("Lose")]
    [SerializeField] private MMF_Player _loseBanner;
    [SerializeField] private GameObject[] _loseSetActiveObjs;
    [Title("Win")]
    [SerializeField] private MMF_Player _winBanner;
    [SerializeField] private LevelButton _nextLevelButton;
    [SerializeField] private GameObject[] _winSetActiveObjs;

    //runtime
    private DeadAlienFeedback _activeDeadAlien;

    public void InitializeWinLose(AlienName player, SceneField level)
    {
        _nextLevelButton?.SetLevelToLoad(level);
        _activeDeadAlien = player switch
        {
            AlienName.PLORPO => _alienFeedbacks[0],
            AlienName.BLORBO => _alienFeedbacks[1],
            AlienName.GLORGO => _alienFeedbacks[2],
            _ => _activeDeadAlien
        };
        if (_finalLevel != null && SceneManager.GetActiveScene().name == _finalLevel.SceneName)
            _nextLevelButtonText.text = _finishGameButtonText;
    }
    
    public void SetWinScreen()
    {
        _loseSetActiveObjs?.ForEach(i => i?.SetActive(false));
        _winSetActiveObjs?.ForEach(i => i?.SetActive(true));

        DOVirtual.DelayedCall(0.05f, _winBanner.PlayFeedbacks, ignoreTimeScale: true);
        Show();
        
        ScreenBlurManager.Instance.BlurScreen();
        DOVirtual.DelayedCall(0.05f, Pause.PauseTime, ignoreTimeScale: true);
    }

    public void SetLoseScreen()
    {
        _loseSetActiveObjs?.ForEach(i => i?.SetActive(true));
        _winSetActiveObjs?.ForEach(i => i?.SetActive(false));
        
        DOVirtual.DelayedCall(0.05f, _loseBanner.PlayFeedbacks, ignoreTimeScale: true);
        ShowAlienDeath(_activeDeadAlien);
        Show();
        
        ScreenBlurManager.Instance.BlurScreen();
        DOVirtual.DelayedCall(0.05f, Pause.PauseTime, ignoreTimeScale: true);
    }

    private void ShowAlienDeath(DeadAlienFeedback active) => _alienFeedbacks.ForEach(i =>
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
