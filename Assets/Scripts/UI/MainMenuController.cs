using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Hollowwood - Main Menu button logic.
/// The buttons call these methods through their OnClick() events (set in the Inspector).
/// </summary>
public class MainMenuController : MonoBehaviour
{
    [Header("Scenes")]
    [Tooltip("Name of the first gameplay scene. It must be added to File > Build Profiles > Scene List.")]
    [SerializeField] private string gameSceneName = "Level01";

    [Header("Panels")]
    [SerializeField] private GameObject settingsPanel;

    private void Start()
    {
        // The settings panel should always start closed.
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    public void PlayGame()
    {
        if (Application.CanStreamedLevelBeLoaded(gameSceneName))
            SceneManager.LoadScene(gameSceneName);
        else
            Debug.LogWarning($"[MainMenu] Scene '{gameSceneName}' is not in the build list yet. (Play button works - no level exists yet.)");
    }

    public void OpenSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);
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
