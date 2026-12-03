using UnityEngine;

public static class PauseController
{
    public static bool isPaused { get; private set; } = false;

    public static void SetPause(bool pause)
    {
        isPaused = pause;        
    }
}
