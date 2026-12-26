using UnityEngine;

public static class VibrationManager
{
    public static void Vibrate()
    {
        if (PlayerPrefs.GetInt("Settings.Vibration", 1) == 0)
            return;

#if UNITY_EDITOR
        Debug.Log("Vibration triggered");
#elif UNITY_ANDROID || UNITY_IOS
        Handheld.Vibrate();
#endif
    }
}