using UnityEngine;

/// <summary>
/// Stores the player's settings (volume, music, quality) with PlayerPrefs and applies them.
/// </summary>
public static class GameSettings
{
    private const string VolumeKey = "Settings.MasterVolume";
    private const string MusicKey = "Settings.Music";
    private const string QualityKey = "Settings.Quality";

    public static float MasterVolume
    {
        get => PlayerPrefs.GetFloat(VolumeKey, 0.8f);
        set
        {
            PlayerPrefs.SetFloat(VolumeKey, Mathf.Clamp01(value));
            AudioListener.volume = Mathf.Clamp01(value);
        }
    }

    public static bool MusicOn
    {
        get => PlayerPrefs.GetInt(MusicKey, 1) == 1;
        set
        {
            PlayerPrefs.SetInt(MusicKey, value ? 1 : 0);
            if (AudioManager.Instance != null) AudioManager.Instance.ApplyMusicSetting();
        }
    }

    public static int Quality
    {
        get => PlayerPrefs.GetInt(QualityKey, QualitySettings.GetQualityLevel());
        set
        {
            PlayerPrefs.SetInt(QualityKey, value);
            QualitySettings.SetQualityLevel(value, true);
        }
    }

    public static void ApplyAll()
    {
        AudioListener.volume = MasterVolume;
        int quality = Quality;
        if (quality >= 0 && quality < QualitySettings.names.Length && quality != QualitySettings.GetQualityLevel())
            QualitySettings.SetQualityLevel(quality, true);
    }
}
