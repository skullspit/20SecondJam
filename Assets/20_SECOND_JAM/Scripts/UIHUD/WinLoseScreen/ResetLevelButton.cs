using UnityEngine;
using UnityEngine.SceneManagement;

public class ResetLevelButton : LevelButton
{
    protected override void OnInteract()
    {
        SceneTransitionManager.Instance.LoadSceneAsync(SceneManager.GetActiveScene().name, postLoadAction: PostLoadActions);
    }
}
