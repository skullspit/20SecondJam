using UnityEngine;

public class PauseUIManager: UIManager<PauseUIManager>
{
    private bool _isPaused = false;
    public bool IsPaused => _isPaused;
    
    public void ToggleState()
    {
        if (_isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    public void PauseGame(bool immediate = false)
    {
        Time.timeScale = 0f;
        _isPaused = true;
        Show();
    }

    public void ResumeGame(bool immediate = false)
    {
        Time.timeScale = 1f;
        _isPaused = false;
        Hide();
    }
}
