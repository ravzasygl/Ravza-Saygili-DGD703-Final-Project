using UnityEngine;

/// <summary>
/// Hollowwood - Main Menu button logic.
/// The buttons call these methods through their OnClick() events (set in the Inspector).
/// </summary>
public class MainMenuController : MonoBehaviour
{
    [Header("Scenes")]
    [Tooltip("Name of the gameplay scene. It must be in File > Build Profiles > Scene List.")]
    [SerializeField] private string gameSceneName = "Game";

    [Header("Panels")]
    [SerializeField] private SettingsPanel settingsPanel;

    public void PlayGame()
    {
        SceneFader.LoadScene(gameSceneName);
    }

    public void OpenSettings()
    {
        if (settingsPanel != null)
            settingsPanel.Open();
    }

    public void QuitGame()
    {
        Debug.Log("[MainMenu] Quit pressed.");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // stop Play Mode inside the editor
#else
        Application.Quit();
#endif
    }
}
