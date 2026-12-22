using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Splash screen: the logo scales up and fades in, the loading bar fills,
/// a "done" punch plays when it is full, then the Main Menu opens automatically.
/// </summary>
public class SplashController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform logo;
    [SerializeField] private CanvasGroup logoGroup;
    [SerializeField] private CanvasGroup titleGroup;
    [SerializeField] private RectTransform loadingBar;
    [SerializeField] private Image loadingFill;
    [SerializeField] private TMP_Text loadingText;

    [Header("Timing")]
    [SerializeField] private float loadDuration = 2.5f;
    [SerializeField] private string nextScene = "MainMenu";

    private void Start()
    {
        loadingFill.fillAmount = 0f;
        logo.localScale = Vector3.one * 0.6f;
        logoGroup.alpha = 0f;
        titleGroup.alpha = 0f;
        loadingText.text = "Loading... 0%";

        Sequence sequence = DOTween.Sequence().SetLink(gameObject);
        sequence.AppendInterval(0.4f);
        sequence.Append(logo.DOScale(1f, 0.9f).SetEase(Ease.OutBack));
        sequence.Join(logoGroup.DOFade(1f, 0.7f));
        sequence.Append(titleGroup.DOFade(1f, 0.5f));
        sequence.Append(loadingFill.DOFillAmount(1f, loadDuration)
                                   .SetEase(Ease.InOutQuad)
                                   .OnUpdate(() => loadingText.text = $"Loading... {Mathf.RoundToInt(loadingFill.fillAmount * 100)}%"));
        sequence.AppendCallback(() =>
        {
            loadingText.text = "Ready";
            AudioManager.Play(AudioManager.Sfx.LoadDone);
        });
        sequence.Append(loadingBar.DOPunchScale(Vector3.one * 0.12f, 0.45f, 8, 0.8f));
        sequence.Join(logo.DOPunchScale(Vector3.one * 0.15f, 0.45f, 8, 0.8f));
        sequence.AppendInterval(0.5f);
        sequence.OnComplete(() => SceneFader.LoadScene(nextScene));
    }
}
