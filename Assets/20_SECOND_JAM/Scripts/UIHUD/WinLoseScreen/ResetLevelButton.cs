using UnityEngine;
using UnityEngine.SceneManagement;

public class ResetLevelButton : GenericButtonToggleBase
{
    protected override void OnInteract()
    {
        SceneTransitionManager.Instance.LoadSceneAsync(SceneManager.GetActiveScene().name);
    }
}
