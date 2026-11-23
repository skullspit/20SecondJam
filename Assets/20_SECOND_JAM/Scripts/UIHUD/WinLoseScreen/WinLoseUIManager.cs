using DG.Tweening;
using MoreMountains.Feedbacks;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinLoseUIManager : UIManager<WinLoseUIManager>
{
    private const string DEATH_COUNTER_PREFIX = "X ";
    private const string NEXT_LEVEL_BUTTON_TEXT = "Next Level";
    
    [SerializeField] private SceneField _finalLevel;
    [SerializeField] private TextMeshProUGUI _nextLevelButtonText;
    [SerializeField] private TextMeshProUGUI _deathCounter;
    [SerializeField] private Image _deathIcon;
    [SerializeField] private string _finishGameButtonText = "Take off!";
    
    [Title("Lose")]
    [SerializeField] private Sprite[] _deathSprites;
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
    private int _deathCount = 0;
    private string _levelName;
    
    
    public void InitializeWinLose(AlienName player, SceneField level)
    {
        string currentSceneName = SceneManager.GetActiveScene().name;
        if (currentSceneName == _levelName)
            return;
        _levelName = currentSceneName;
        _deathCount = 0;
        _nextLevelButton?.SetLevelToLoad(level);
        _activeAlien = player switch
        {
            AlienName.BLORBO => (_alienFeedbacksLoser[0], _alienFeedbacksWinner[0]),
            AlienName.PLORPO => (_alienFeedbacksLoser[1], _alienFeedbacksWinner[1]),
            AlienName.GLORGO => (_alienFeedbacksLoser[2], _alienFeedbacksWinner[2]),
            _ => _activeAlien
        };
        _deathIcon.sprite = player switch
        {
            AlienName.BLORBO => _deathSprites[0],
            AlienName.PLORPO => _deathSprites[1],
            AlienName.GLORGO => _deathSprites[2],
            _ => _deathIcon.sprite
        };
        if (_finalLevel != null && currentSceneName == _finalLevel.SceneName)
            _nextLevelButtonText.text = _finishGameButtonText;
        else
            _nextLevelButtonText.text = NEXT_LEVEL_BUTTON_TEXT;
    }
    
    public void SetWinScreen()
    {
        SetDeathCounter();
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
        _deathCount++;
        SetDeathCounter();
        _loseSetActiveObjs?.ForEach(i => i?.SetActive(true));
        _winSetActiveObjs?.ForEach(i => i?.SetActive(false));
        
        DOVirtual.DelayedCall(0.05f, _loseBanner.PlayFeedbacks, ignoreTimeScale: true);
        ShowAlienFeedback(_activeAlien.Item1, _alienFeedbacksLoser);
        Show();
        
        ScreenBlurManager.Instance.BlurScreen();
        DOVirtual.DelayedCall(0.05f, Pause.PauseTime, ignoreTimeScale: true);
    }

    private void SetDeathCounter() => _deathCounter.text = DEATH_COUNTER_PREFIX + _deathCount;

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
