using UnityEngine;

    public class Initializer
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Execute()
        {
            // check if the persistent system already exists
            GameObject existingObject = GameObject.Find("Persistent Systems");

            if (existingObject != null)
            {
                // DebugLoggerManager.DebugLog("Persistent systems already exist, moving to DontDestroyOnLoad.", null, DebuggerType.Systems);
                //if one in the scene exists, make it not destroy on load
                Object.DontDestroyOnLoad(existingObject);
                return;
            }

            Object.DontDestroyOnLoad(Object.Instantiate(Resources.Load("Persistent Systems")));
            // DebugLoggerManager.DebugLog("Loaded persistant systems from Initializer script", null, DebuggerType.Systems);
        }
    }
