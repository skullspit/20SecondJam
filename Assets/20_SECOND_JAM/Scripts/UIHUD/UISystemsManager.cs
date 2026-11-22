using System.Linq;
using UnityEngine;

public class UISystemsManager : GenericSingleton<UISystemsManager>
{
    private static readonly string[] NO_UI_SCENE_NAMES =
    {
        GenericUIManagerBase.MAIN_MENU_SCENE_NAME
    };
    public static readonly string[] NO_RESET_SCREENS =
    {
        GenericUIManagerBase.MAIN_MENU_SCENE_NAME,
        "OutroCG"
    };

    private void OnEnable()
    {
        SceneTransitionManager.SceneLoadedFinished += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneTransitionManager.SceneLoadedFinished -= OnSceneLoaded;
    }
    private void OnSceneLoaded() => OnSceneLoaded("");

    //hide both on base initialize AND manager here so when we go back and forth between title and gameplay, it still sets it properly 
    private void OnSceneLoaded(string sceneName)
    {
        GenericUIManagerBase[] uiManagers =
            FindObjectsByType<GenericUIManagerBase>(FindObjectsSortMode.None);
        if (NO_UI_SCENE_NAMES.Contains(sceneName))
        {
            foreach (GenericUIManagerBase ui in uiManagers)
                    ui.Hide(true);
            MainMenuController.Instance.Show();
            return;
        }

        foreach (GenericUIManagerBase ui in uiManagers)
            if (ui.VisibleOnAwake)
                ui.Show();
    }
}
