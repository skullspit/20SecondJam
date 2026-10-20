using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneHandler : MonoBehaviour
{
    public void LoadScene(string sceneName)
    {
        DebugLoggerManager.DebugLog($"Loading Scene: <color=cyan>{sceneName}</color>", null, DebuggerType.Systems);
        SceneManager.LoadScene(sceneName);
    }

    public void Quit()
    {
        DebugLoggerManager.DebugLog("Quitting...", null);
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#endif
    }
}
