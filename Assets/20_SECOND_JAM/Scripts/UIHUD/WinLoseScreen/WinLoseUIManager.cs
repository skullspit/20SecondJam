using DG.Tweening;
using MoreMountains.Feedbacks;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinLoseUIManager : UIManager<WinLoseUIManager>
{
    [SerializeField] private SceneField _finalLevel;
    [SerializeField] private TextMeshProUGUI _nextLevelButtonText;
    [SerializeField] private string _finishGameButtonText = "Take off!";
    
    [Title("Lose")]
    [SerializeField] private AlienFeedback[] _alienFeedbacksLoser;
    [SerializeField] private MMF_Player _loseBanner;
    [SerializeField] private GameObject[] _loseSetActiveObjs;
    [Title("Win")]
    [SerializeField] private AlienFeedback[] _alienFeedbacksWinner;
    [SerializeField] private MMF_Player _winBanner;
    [SerializeField] private LevelButton _nextLevelButton;
    [SerializeField] private GameObject[] _winSetActiveObjs;

    //runtime
    private (AlienFeedback, AlienFeedback) _activeAlien;

    public void InitializeWinLose(AlienName player, SceneField level)
    {
        _nextLevelButton?.SetLevelToLoad(level);
        _activeAlien = player switch
        {
            AlienName.BLORBO => (_alienFeedbacksLoser[0], _alienFeedbacksWinner[0]),
            AlienName.PLORPO => (_alienFeedbacksLoser[1], _alienFeedbacksWinner[1]),
            AlienName.GLORGO => (_alienFeedbacksLoser[2], _alienFeedbacksWinner[2]),
            _ => _activeAlien
        };
        if (_finalLevel != null && SceneManager.GetActiveScene().name == _finalLevel.SceneName)
            _nextLevelButtonText.text = _finishGameButtonText;
    }
    
    public void SetWinScreen()
    {
        _loseSetActiveObjs?.ForEach(i => i?.SetActive(false));
        _winSetActiveObjs?.ForEach(i => i?.SetActive(true));

        DOVirtual.DelayedCall(0.05f, _winBanner.PlayFeedbacks, ignoreTimeScale: true);
        ShowAlienFeedback(_activeAlien.Item2, _alienFeedbacksWinner);
        Show();
        
        ScreenBlurManager.Instance.BlurScreen();
        DOVirtual.DelayedCall(0.05f, Pause.PauseTime, ignoreTimeScale: true);
    }

    public void SetLoseScreen()
    {
        _loseSetActiveObjs?.ForEach(i => i?.SetActive(true));
        _winSetActiveObjs?.ForEach(i => i?.SetActive(false));
        
        DOVirtual.DelayedCall(0.05f, _loseBanner.PlayFeedbacks, ignoreTimeScale: true);
        ShowAlienFeedback(_activeAlien.Item1, _alienFeedbacksLoser);
        Show();
        
        ScreenBlurManager.Instance.BlurScreen();
        DOVirtual.DelayedCall(0.05f, Pause.PauseTime, ignoreTimeScale: true);
    }

    private void ShowAlienFeedback(AlienFeedback active, AlienFeedback[] list) => list.ForEach(i =>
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
