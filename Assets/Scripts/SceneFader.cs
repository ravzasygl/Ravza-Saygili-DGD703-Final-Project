using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Fades the screen in when a scene starts and fades to black before loading the next scene.
/// </summary>
public class SceneFader : MonoBehaviour
{
    private static SceneFader instance;

    [SerializeField] private CanvasGroup fadeGroup;
    [SerializeField] private float fadeDuration = 0.5f;

    private bool isLoading;

    private void Awake()
    {
        instance = this;
        fadeGroup.alpha = 1f;
        fadeGroup.blocksRaycasts = true;
        fadeGroup.DOFade(0f, fadeDuration)
                 .SetUpdate(true)
                 .SetLink(gameObject)
                 .OnComplete(() => fadeGroup.blocksRaycasts = false);
    }

    public static void LoadScene(string sceneName)
    {
        if (instance == null)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
            return;
        }
        instance.FadeOutAndLoad(sceneName);
    }

    private void FadeOutAndLoad(string sceneName)
    {
        if (isLoading) return;
        isLoading = true;
        fadeGroup.blocksRaycasts = true;
        fadeGroup.DOKill();
        fadeGroup.DOFade(1f, fadeDuration)
                 .SetUpdate(true)
                 .SetLink(gameObject)
                 .OnComplete(() =>
                 {
                     Time.timeScale = 1f;
                     SceneManager.LoadScene(sceneName);
                 });
    }
}
