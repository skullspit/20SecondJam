using UnityEngine;

public static class Pause
{
    public static void PauseTime() => Time.timeScale = 0f;
    public static void UnPauseTime() => Time.timeScale = 1f;
    
}
