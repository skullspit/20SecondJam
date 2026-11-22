using UnityEngine;
using FMODUnity;

public class UnfocusAudioManager : MonoBehaviour
{
    private void OnApplicationFocus(bool hasFocus)
    {
        if (!RuntimeManager.StudioSystem.isValid()) return;
        RuntimeManager.PauseAllEvents(!hasFocus);

        if (!hasFocus)
        {
            RuntimeManager.CoreSystem.mixerSuspend();
        }
        else
        {
            RuntimeManager.CoreSystem.mixerResume();
        }
    }
}
