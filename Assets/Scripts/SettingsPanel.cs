using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Settings screen: master volume, music on/off and graphics quality, plus a Back button.
/// Opens with a pop + fade and closes faster. Used from the Main Menu and from the Pause menu.
/// </summary>
public class SettingsPanel : MonoBehaviour
{
    public static bool IsAnyOpen { get; private set; }

    [Header("References")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform window;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private Button backButton;

    [Header("Animation")]
    [SerializeField] private float openDuration = 0.35f;
    [SerializeField] private float closeDuration = 0.18f;

    [Header("Events")]
    public UnityEvent onClosed = new UnityEvent();

    private bool isOpen;
    private bool initialised;

    private void Initialise()
    {
        if (initialised) return;
        initialised = true;

        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(new System.Collections.Generic.List<string>(QualitySettings.names));

        volumeSlider.onValueChanged.AddListener(value => GameSettings.MasterVolume = value);
        musicToggle.onValueChanged.AddListener(value =>
        {
            GameSettings.MusicOn = value;
            AudioManager.Play(AudioManager.Sfx.Click, 0.6f);
        });
        qualityDropdown.onValueChanged.AddListener(value => GameSettings.Quality = value);
        backButton.onClick.AddListener(Close);
    }

    public void Open()
    {
        gameObject.SetActive(true);
        Initialise();

        volumeSlider.SetValueWithoutNotify(GameSettings.MasterVolume);
        musicToggle.SetIsOnWithoutNotify(GameSettings.MusicOn);
        qualityDropdown.SetValueWithoutNotify(QualitySettings.GetQualityLevel());

        isOpen = true;
        IsAnyOpen = true;
        canvasGroup.DOKill();
        window.DOKill();
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
        window.localScale = Vector3.one * 0.85f;

        canvasGroup.DOFade(1f, openDuration * 0.8f).SetUpdate(true).SetLink(gameObject);
        window.DOScale(1f, openDuration).SetEase(Ease.OutBack).SetUpdate(true).SetLink(gameObject);
        AudioManager.Play(AudioManager.Sfx.PanelOpen, 0.7f);
    }

    public void Close()
    {
        if (!isOpen) return;
        isOpen = false;
        canvasGroup.interactable = false;
        PlayerPrefs.Save();

        canvasGroup.DOKill();
        window.DOKill();
        canvasGroup.DOFade(0f, closeDuration).SetUpdate(true).SetLink(gameObject);
        window.DOScale(0.9f, closeDuration).SetEase(Ease.InBack).SetUpdate(true).SetLink(gameObject)
              .OnComplete(() =>
              {
                  IsAnyOpen = false;
                  gameObject.SetActive(false);
                  onClosed.Invoke();
              });
        AudioManager.Play(AudioManager.Sfx.PanelClose, 0.7f);
    }

    private void Update()
    {
        if (isOpen && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Close();
    }

    private void OnDestroy()
    {
        if (isOpen) IsAnyOpen = false;
    }
}
