using UnityEngine;

/// <summary>
/// Runs the game: levels, lives, timer, feathers and score.
/// Talks to the HUD, the player and the result panel.
/// </summary>
public class GameManager : MonoBehaviour
{
    public enum State { Starting, Playing, Paused, LevelComplete, GameOver, Won }

    public static GameManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private Level[] levels;
    [SerializeField] private PlayerController player;
    [SerializeField] private CameraFollow cameraFollow;
    [SerializeField] private HUDController hud;
    [SerializeField] private ResultPanel resultPanel;

    [Header("Rules")]
    [SerializeField] private int startLives = 3;
    [SerializeField] private float killY = -7f;
    [SerializeField] private int pointsPerFeather = 100;
    [SerializeField] private int pointsPerSecondLeft = 10;

    public State CurrentState { get; private set; } = State.Starting;
    public bool CanPlayerMove => CurrentState == State.Playing;
    public bool CanPause => CurrentState == State.Playing || CurrentState == State.Paused;

    private int lives;
    private int levelIndex;
    private int feathersInLevel;
    private int totalFeathersCollected;
    private int totalFeathers;
    private int score;
    private float timeLeft;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    private void Start()
    {
        lives = startLives;
        foreach (var level in levels) totalFeathers += level.FeatherCount;
        hud.SetLives(lives);
        StartLevel(0);
    }

    private void StartLevel(int index)
    {
        levelIndex = index;
        for (int i = 0; i < levels.Length; i++)
            levels[i].gameObject.SetActive(i == index);

        Level level = levels[index];
        feathersInLevel = 0;
        timeLeft = level.TimeLimit;

        player.Respawn(level.SpawnPoint.position);
        cameraFollow.SetBounds(level.MinX, level.MaxX);
        cameraFollow.SnapToTarget();

        hud.SetLevel(index + 1);
        hud.SetFeathers(0, level.FeatherCount, false);
        hud.SetTime(timeLeft);

        CurrentState = State.Starting;
        hud.ShowBanner($"LEVEL {index + 1}", $"Collect {level.FeatherCount} feathers", 1.4f, () => CurrentState = State.Playing);
    }

    private void Update()
    {
        if (CurrentState != State.Playing) return;

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            hud.SetTime(0f);
            EndGame(false);
            return;
        }
        hud.SetTime(timeLeft);

        if (player.transform.position.y < killY)
            PlayerHurt();
    }

    public void CollectFeather()
    {
        if (CurrentState != State.Playing) return;

        Level level = levels[levelIndex];
        feathersInLevel++;
        totalFeathersCollected++;
        score += pointsPerFeather;
        AudioManager.Play(AudioManager.Sfx.Collect);
        hud.SetFeathers(feathersInLevel, level.FeatherCount, true);

        if (feathersInLevel >= level.FeatherCount)
        {
            level.Gate.Unlock();
            hud.ShowHint("The old gate is open!");
        }
    }

    public void PlayerHurt()
    {
        if (CurrentState != State.Playing || player.IsInvulnerable) return;

        lives--;
        AudioManager.Play(AudioManager.Sfx.Hurt);
        hud.LoseLife(lives);

        if (lives <= 0)
        {
            player.Die();
            EndGame(false);
            return;
        }
        player.Respawn(levels[levelIndex].SpawnPoint.position, true);
    }

    public void ReachGate()
    {
        if (CurrentState != State.Playing) return;
        CurrentState = State.LevelComplete;

        int secondsLeft = Mathf.CeilToInt(timeLeft);
        int bonus = secondsLeft * pointsPerSecondLeft;
        score += bonus;
        player.Freeze();

        if (levelIndex + 1 < levels.Length)
        {
            AudioManager.Play(AudioManager.Sfx.LevelComplete);
            hud.ShowBanner("LEVEL COMPLETE", $"+{bonus} time bonus", 1.6f, () => StartLevel(levelIndex + 1));
        }
        else
        {
            EndGame(true);
        }
    }

    private void EndGame(bool won)
    {
        CurrentState = won ? State.Won : State.GameOver;
        player.Freeze();
        AudioManager.Play(won ? AudioManager.Sfx.Win : AudioManager.Sfx.Lose);
        resultPanel.Show(won, totalFeathersCollected, totalFeathers, levelIndex + 1, score);
    }

    public void SetPaused(bool paused)
    {
        if (paused && CurrentState == State.Playing)
        {
            CurrentState = State.Paused;
            Time.timeScale = 0f;
        }
        else if (!paused && CurrentState == State.Paused)
        {
            CurrentState = State.Playing;
            Time.timeScale = 1f;
        }
    }
}
