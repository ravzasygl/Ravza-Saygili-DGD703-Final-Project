using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Pause screen: opens with ESC or the HUD pause button and stops the game.
/// Resume, Settings and Main Menu options.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private CanvasGroup panelGroup;
    [SerializeField] private RectTransform window;
    [SerializeField] private SettingsPanel settingsPanel;
    [SerializeField] private string mainMenuScene = "MainMenu";

    private bool isOpen;
    private bool isClosing;

    private void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;
        if (SettingsPanel.IsAnyOpen) return; // ESC closes Settings first

        if (isOpen) Resume();
        else Open();
    }

    public void TogglePause()
    {
        if (isOpen) Resume();
        else Open();
    }

    public void Open()
    {
        var game = GameManager.Instance;
        if (isOpen || game == null || game.CurrentState != GameManager.State.Playing) return;

        isOpen = true;
        game.SetPaused(true);
        pausePanel.SetActive(true);

        panelGroup.DOKill();
        window.DOKill();
        panelGroup.alpha = 0f;
        panelGroup.interactable = true;
        window.localScale = Vector3.one * 0.85f;
        panelGroup.DOFade(1f, 0.25f).SetUpdate(true).SetLink(gameObject);
        window.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);
        AudioManager.Play(AudioManager.Sfx.PanelOpen, 0.7f);
    }

    public void Resume()
    {
        if (!isOpen || isClosing) return;
        isClosing = true;
        panelGroup.interactable = false;

        panelGroup.DOKill();
        window.DOKill();
        panelGroup.DOFade(0f, 0.18f).SetUpdate(true).SetLink(gameObject);
        window.DOScale(0.9f, 0.18f).SetEase(Ease.InBack).SetUpdate(true).SetLink(gameObject)
              .OnComplete(() =>
              {
                  pausePanel.SetActive(false);
                  isOpen = false;
                  isClosing = false;
                  if (GameManager.Instance != null) GameManager.Instance.SetPaused(false);
              });
        AudioManager.Play(AudioManager.Sfx.PanelClose, 0.7f);
    }

    public void OpenSettings()
    {
        if (settingsPanel != null) settingsPanel.Open();
    }

    public void GoToMainMenu()
    {
        SceneFader.LoadScene(mainMenuScene);
    }
}
