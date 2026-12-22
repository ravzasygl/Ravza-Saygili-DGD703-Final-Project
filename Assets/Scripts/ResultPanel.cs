using DG.Tweening;
using TMPro;
using UnityEngine;

/// <summary>
/// Game Over / Win screen: scales and fades in, shows the result and counts the score up.
/// Restart and Main Menu buttons.
/// </summary>
public class ResultPanel : MonoBehaviour
{
    [SerializeField] private CanvasGroup panelGroup;
    [SerializeField] private RectTransform window;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text subtitleText;
    [SerializeField] private TMP_Text feathersText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private string gameScene = "Game";
    [SerializeField] private string mainMenuScene = "MainMenu";

    public void Show(bool won, int feathers, int totalFeathers, int reachedLevel, int score)
    {
        gameObject.SetActive(true);

        titleText.text = won ? "YOU WIN" : "GAME OVER";
        subtitleText.text = won ? "The ravens have their feathers back." : "The forest keeps its secrets... for now.";
        feathersText.text = $"Feathers   {feathers} / {totalFeathers}";
        levelText.text = won ? "All levels cleared" : $"Reached level {reachedLevel}";
        scoreText.text = "SCORE   0";

        panelGroup.alpha = 0f;
        panelGroup.interactable = false;
        window.localScale = Vector3.one * 0.6f;

        int shownScore = 0;
        Sequence sequence = DOTween.Sequence().SetUpdate(true).SetLink(gameObject);
        sequence.AppendInterval(0.6f);
        sequence.Append(panelGroup.DOFade(1f, 0.35f));
        sequence.Join(window.DOScale(1f, 0.55f).SetEase(Ease.OutBack));
        sequence.Append(DOTween.To(() => shownScore, value =>
        {
            shownScore = value;
            scoreText.text = $"SCORE   {value}";
        }, score, 1.2f).SetEase(Ease.OutQuad));
        sequence.Append(scoreText.transform.DOPunchScale(Vector3.one * 0.25f, 0.4f, 8));
        sequence.OnComplete(() => panelGroup.interactable = true);
        sequence.InsertCallback(0.95f, () => panelGroup.interactable = true);
    }

    public void Restart()
    {
        SceneFader.LoadScene(gameScene);
    }

    public void GoToMainMenu()
    {
        SceneFader.LoadScene(mainMenuScene);
    }
}
