using UnityEngine;

/// <summary>
/// Plays the background music and all sound effects. Lives across scenes (one instance).
/// Every scene has one; duplicates destroy themselves so any scene can be tested on its own.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public enum Sfx { Click, PanelOpen, PanelClose, LoadDone, Collect, Jump, Hurt, DoorOpen, LevelComplete, Win, Lose, Tick }

    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [Tooltip("One clip per Sfx entry, in the same order.")]
    [SerializeField] private AudioClip[] sfxClips = new AudioClip[12];

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        GameSettings.ApplyAll();
        ApplyMusicSetting();
        if (musicSource != null && !musicSource.isPlaying) musicSource.Play();
    }

    public void ApplyMusicSetting()
    {
        if (musicSource != null) musicSource.mute = !GameSettings.MusicOn;
    }

    public static void Play(Sfx sfx, float volume = 1f)
    {
        if (Instance == null || Instance.sfxSource == null) return;
        int index = (int)sfx;
        if (index < Instance.sfxClips.Length && Instance.sfxClips[index] != null)
            Instance.sfxSource.PlayOneShot(Instance.sfxClips[index], volume);
    }
}
