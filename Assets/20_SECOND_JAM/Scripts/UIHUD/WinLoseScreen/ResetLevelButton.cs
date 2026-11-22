using System.Linq;
using UnityEngine.SceneManagement;

public class ResetLevelButton : LevelButton
{
    protected override void OnInteract()
    {
        ResetLevel();
    }

    public static void ResetLevel()
    {       
        string currentScene = SceneManager.GetActiveScene().name;
        if (UISystemsManager.NO_RESET_SCREENS.Contains(currentScene))   
            return;
        SceneTransitionManager.Instance.LoadSceneAsync(SceneManager.GetActiveScene().name, postLoadAction: PostLoadActions);
    }
}
