using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// In-game HUD: feather counter, timer, lives, level number, level banners and hints.
/// Every value change has a small juice effect.
/// </summary>
public class HUDController : MonoBehaviour
{
    [Header("Feathers")]
    [SerializeField] private RectTransform featherGroup;
    [SerializeField] private TMP_Text featherText;

    [Header("Timer")]
    [SerializeField] private RectTransform timerGroup;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private Image clockIcon;
    [SerializeField] private int warningSeconds = 10;
    [SerializeField] private Color normalColor = new Color32(0xE8, 0xE2, 0xD0, 0xFF);
    [SerializeField] private Color warningColor = new Color32(0xA8, 0x9F, 0xC0, 0xFF);

    [Header("Lives")]
    [SerializeField] private Image[] lifeIcons;

    [Header("Level")]
    [SerializeField] private TMP_Text levelText;

    [Header("Banner")]
    [SerializeField] private CanvasGroup bannerGroup;
    [SerializeField] private TMP_Text bannerTitle;
    [SerializeField] private TMP_Text bannerSubtitle;

    [Header("Hint")]
    [SerializeField] private CanvasGroup hintGroup;
    [SerializeField] private TMP_Text hintText;

    private int lastShownSecond = -1;
    private Vector2 timerBasePosition;

    private void Awake()
    {
        timerBasePosition = timerGroup.anchoredPosition;
        bannerGroup.alpha = 0f;
        hintGroup.alpha = 0f;
    }

    public void SetLevel(int level)
    {
        levelText.text = $"LEVEL {level}";
        levelText.transform.DOKill(true);
        levelText.transform.DOPunchScale(Vector3.one * 0.2f, 0.4f, 6, 0.8f).SetLink(gameObject);
    }

    public void SetFeathers(int collected, int total, bool animate)
    {
        featherText.text = $"{collected} / {total}";
        if (!animate) return;
        featherGroup.DOKill(true);
        featherGroup.DOPunchScale(Vector3.one * 0.35f, 0.4f, 8, 0.8f).SetLink(gameObject);
    }

    public void SetTime(float secondsLeft)
    {
        int seconds = Mathf.CeilToInt(Mathf.Max(0f, secondsLeft));
        if (seconds == lastShownSecond) return;
        lastShownSecond = seconds;
        timerText.text = $"{seconds / 60:00}:{seconds % 60:00}";

        if (seconds <= warningSeconds && seconds > 0)
        {
            timerGroup.DOKill(true);
            timerGroup.anchoredPosition = timerBasePosition;
            timerGroup.DOShakeAnchorPos(0.35f, 10f, 20).SetLink(gameObject);
            timerText.DOKill();
            timerText.color = warningColor;
            timerText.DOColor(normalColor, 0.6f).SetLink(gameObject);
            clockIcon.transform.DOKill(true);
            clockIcon.transform.DOPunchRotation(new Vector3(0, 0, 25f), 0.35f, 10).SetLink(gameObject);
            AudioManager.Play(AudioManager.Sfx.Tick, 0.7f);
        }
        else
        {
            timerText.color = normalColor;
        }
    }

    public void SetLives(int lives)
    {
        for (int i = 0; i < lifeIcons.Length; i++)
        {
            var color = lifeIcons[i].color;
            color.a = i < lives ? 1f : 0.2f;
            lifeIcons[i].color = color;
        }
    }

    public void LoseLife(int livesLeft)
    {
        if (livesLeft < 0 || livesLeft >= lifeIcons.Length) return;
        Image icon = lifeIcons[livesLeft];
        icon.transform.DOKill(true);
        icon.transform.DOShakeRotation(0.5f, new Vector3(0, 0, 45f), 14).SetLink(gameObject);
        icon.transform.DOPunchScale(Vector3.one * 0.4f, 0.4f, 8).SetLink(gameObject);
        icon.DOFade(0.2f, 0.5f).SetLink(gameObject);
    }

    public void ShowBanner(string title, string subtitle, float hold, Action onDone)
    {
        bannerTitle.text = title;
        bannerSubtitle.text = subtitle;
        bannerGroup.DOKill();
        bannerGroup.transform.DOKill();
        bannerGroup.alpha = 0f;
        bannerGroup.transform.localScale = Vector3.one * 0.7f;

        Sequence sequence = DOTween.Sequence().SetLink(gameObject);
        sequence.Append(bannerGroup.DOFade(1f, 0.35f));
        sequence.Join(bannerGroup.transform.DOScale(1f, 0.5f).SetEase(Ease.OutBack));
        sequence.AppendInterval(hold);
        sequence.Append(bannerGroup.DOFade(0f, 0.35f));
        sequence.Join(bannerGroup.transform.DOScale(1.15f, 0.35f));
        sequence.OnComplete(() => onDone?.Invoke());
    }

    public void ShowHint(string text)
    {
        hintText.text = text;
        hintGroup.DOKill();
        hintGroup.transform.DOKill();
        hintGroup.alpha = 0f;
        hintGroup.transform.localScale = Vector3.one * 0.85f;

        Sequence sequence = DOTween.Sequence().SetLink(gameObject);
        sequence.Append(hintGroup.DOFade(1f, 0.3f));
        sequence.Join(hintGroup.transform.DOScale(1f, 0.4f).SetEase(Ease.OutBack));
        sequence.AppendInterval(1.8f);
        sequence.Append(hintGroup.DOFade(0f, 0.4f));
    }
}
