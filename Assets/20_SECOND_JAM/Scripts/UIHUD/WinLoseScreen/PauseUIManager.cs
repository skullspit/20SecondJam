using UnityEngine;

public class PauseUIManager: UIManager<PauseUIManager>
{
    private bool _gameIsPaused = false;
    public bool GameIsPaused => _gameIsPaused;
    
    public void ToggleState()
    {
        if (_gameIsPaused)
            ResumeGame();
        else
            PauseGame();
    }

    public void PauseGame(bool immediate = false, bool blurScreen = true)
    {
        Pause.PauseTime();
        _gameIsPaused = true;
        if (blurScreen)
            ScreenBlurManager.Instance.BlurScreen();
        Show();
    }

    public void ResumeGame(bool immediate = false)
    {
        Pause.UnPauseTime();
        _gameIsPaused = false;
        ScreenBlurManager.Instance.UnblurScreen(0);
        Hide();
    }
}
