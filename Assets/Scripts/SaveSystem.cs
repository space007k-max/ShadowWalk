using UnityEngine;

public static class SaveSystem
{
    private const string LastLevelKey = "lastLevel";
    private const string TutorialDoneKey = "tutorialDone";
    private const string VolumeKey = "volume";
    private const string BestTimePrefix = "bestTime_";

    public static int LastLevel
    {
        get => Mathf.Max(0, PlayerPrefs.GetInt(LastLevelKey, 0));
        set
        {
            PlayerPrefs.SetInt(LastLevelKey, Mathf.Max(0, value));
            PlayerPrefs.Save();
        }
    }

    public static bool TutorialDone
    {
        get => PlayerPrefs.GetInt(TutorialDoneKey, 0) == 1;
        set
        {
            PlayerPrefs.SetInt(TutorialDoneKey, value ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

    public static float Volume
    {
        get => Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 0.8f));
        set
        {
            PlayerPrefs.SetFloat(VolumeKey, Mathf.Clamp01(value));
            PlayerPrefs.Save();
        }
    }

    public static float GetBestTime(int level)
    {
        return PlayerPrefs.GetFloat(BestTimePrefix + level, -1f);
    }

    public static bool TrySetBestTime(int level, float time)
    {
        float best = GetBestTime(level);
        if (best >= 0f && time >= best) return false;

        PlayerPrefs.SetFloat(BestTimePrefix + level, time);
        PlayerPrefs.Save();
        return true;
    }

    public static void ResetAll(int maxLevels = 20)
    {
        PlayerPrefs.DeleteKey(LastLevelKey);
        PlayerPrefs.DeleteKey(TutorialDoneKey);
        for (int i = 0; i < maxLevels; i++)
            PlayerPrefs.DeleteKey(BestTimePrefix + i);
        PlayerPrefs.Save();
    }
}
