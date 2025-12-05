using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

[System.Serializable]
public struct ScoreColorStep
{
    public int minScore;
    public int maxScore;
    public Gradient colorGradient;

    public Color Evaluate(float score)
    {
        float t = Mathf.InverseLerp(minScore, maxScore, score);
        return colorGradient.Evaluate(t);
    }
}

public class GameManager : MonoBehaviour
{

    public static GameManager Instance;

    [Header("Player Configurations")]
    public int maxBullets = 5;
    public bool hasInfiniteBullets = false;
    public float bulletDestroyedAfterTime = 2f;
    public float maxGlideTime = 2f;

    [Header("Game Configurations")]
    public Transform scoreFloatDirectionTransform;


    public float previousHighScore = 0f;
    public float highScore = 0f;
    public float currentScore = 0f;
    public float currentPlatformSpeed = 15f;
    public float currentPlatformSpawnInterval = 1f;
    public float currentScoreRate = 1f;
    public float slowdownControl = 0.001f;

    public bool hasDecision = true;
    public int currentScoreDecisionThreshold = 1000;
    public int defaultIncrementDecisionThreshold = 1000;

    public List<ScoreColorStep> scoreColorSteps;

    [Header("GameState(Dont Touch)")]
    public bool hasStarted = false;
    public bool isPaused = false;
    public bool isGameOver = false;
    public bool isAllStatePause = false;

    [Header("Progression Settings")]
    [SerializeField] private float speedIncreaseRate = 0.1f;
    [SerializeField] private float scoreRateIncrease = 0.05f;
    [SerializeField] private float spawnIntervalDecreaseRate = 0.01f;
    [SerializeField] private float maxPlatformSpeed = 50f;
    [SerializeField] private float maxScoreRate = 10f;
    [SerializeField] private float minPlatformSpawnInterval = 0.2f;

    private float defaultScoreRate;
    private float defaultPlatformSpeed;
    private float defaultPlatformSpawnInterval;
    private int defaultScoreDecisionThreshold;

    private void OnEnable()
    {
        GameEvents.OnGameHome += MainMenu;
        GameEvents.OnGameStart += PlayGame;
        GameEvents.OnPlayerDeath += PauseAllStates;
        GameEvents.OnGameOver += PauseAllStates;
        GameEvents.OnGameOver += GameOver;
        GameEvents.OnGameRestart += ResetState;
        GameEvents.OnGameRestart += RestartGame;
        GameEvents.OnDecisionStart += PauseAllStates;
        GameEvents.OnContinueAttempt += IncreaseDecisionThreshold;
        GameEvents.OnContinueAttempt += UnpauseAllStates;
        GameEvents.OnGiveUp += PauseAllStates;
    }

    private void OnDisable()
    {
        GameEvents.OnGameHome -= MainMenu;
        GameEvents.OnGameStart -= PlayGame;
        GameEvents.OnPlayerDeath -= PauseAllStates;
        GameEvents.OnGameOver -= PauseAllStates;
        GameEvents.OnGameOver -= GameOver;
        GameEvents.OnGameRestart -= RestartGame;
        GameEvents.OnGameRestart -= ResetState;
        GameEvents.OnDecisionStart -= PauseAllStates;
        GameEvents.OnContinueAttempt -= IncreaseDecisionThreshold;
        GameEvents.OnContinueAttempt -= UnpauseAllStates;
        GameEvents.OnGiveUp -= PauseAllStates;
    }

    private void Awake()
    {
        // Load the saved high score
        highScore = PlayerPrefs.GetFloat("HighScore", 0f);

        defaultPlatformSpeed = currentPlatformSpeed;
        defaultScoreRate = currentScoreRate;
        defaultPlatformSpawnInterval = currentPlatformSpawnInterval;
        defaultScoreDecisionThreshold = currentScoreDecisionThreshold;
        ResetState();

        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        UpdateCursorState();

        if (!isGameOver && !isAllStatePause && hasStarted)
        {
            currentScore += currentScoreRate * Time.deltaTime;

            float progressionFactor = 1f / (1f + currentScore * slowdownControl);

            if (currentPlatformSpeed < maxPlatformSpeed)
                currentPlatformSpeed += speedIncreaseRate * progressionFactor * Time.deltaTime;

            if (currentScoreRate < maxScoreRate)
                currentScoreRate += scoreRateIncrease * progressionFactor * Time.deltaTime;

            if (currentPlatformSpawnInterval > minPlatformSpawnInterval)
                currentPlatformSpawnInterval -= spawnIntervalDecreaseRate * progressionFactor * Time.deltaTime;
        }
    }

    public void SetPlatformSpeed(float speed)
    {
        currentPlatformSpeed = speed;
    }

    public void SetScoreRate(float scoreRate)
    {
        currentScoreRate = scoreRate;
    }

    public void AddScore(float baseScore)
    {
        float finalScore = ComboManager.Instance != null
            ? ComboManager.Instance.ApplyMultiplier(baseScore)
            : baseScore;

        currentScore += finalScore;
    }


    public void PlayGame()
    {
        hasStarted = true;
    }

    public void MainMenu()
    {
        AudioManager.Instance.ContinueMusic();
        hasStarted = false;
        RestartGame();
    }

    public void GameOver()
    {
        isGameOver = true;
        AudioManager.Instance.StopMusic();
        AudioManager.Instance.PlaySFX("GameOver");
        previousHighScore = highScore;
        if (currentScore > highScore)
        {
            highScore = currentScore;
            PlayerPrefs.SetFloat("HighScore", highScore);
        }
    }
    private void UpdateCursorState()
    {
        if (!hasStarted || isGameOver || isPaused || isAllStatePause)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void RestartGame()
    {
        ResetState();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Stop play mode in editor
#else
        Application.Quit();
#endif
    }

    public void PauseGame()
    {
        if (!isPaused)
        {
            AudioManager.Instance.PauseSFX();
            AudioManager.Instance.PauseMusic();
            Time.timeScale = 0f;
            isPaused = true;
        }
    }

    public void UnpauseGame()
    {
        if (isPaused)
        {
            AudioManager.Instance.ContinueSFX();
            AudioManager.Instance.ContinueMusic();
            Time.timeScale = 1f;
            isPaused = false;
        }
    }

    private void PauseAllStates()
    {
        isAllStatePause = true;
    }

    private void UnpauseAllStates()
    {
        isAllStatePause = false;
    }

    private void ResetState()
    {
        currentPlatformSpeed = defaultPlatformSpeed;
        currentScoreRate = defaultScoreRate;
        currentPlatformSpawnInterval = defaultPlatformSpawnInterval;
        currentScoreDecisionThreshold = defaultScoreDecisionThreshold;

        currentScore = 0;
        isAllStatePause = false;
        isGameOver = false;
        isPaused = false;
        Time.timeScale = 1f;
    }

    public float GetDynamicSpawnInterval()
    {

        float speedFactor = currentPlatformSpeed / defaultPlatformSpeed;
        float adjustedInterval = defaultPlatformSpawnInterval / speedFactor;
        return Mathf.Clamp(adjustedInterval, minPlatformSpawnInterval, defaultPlatformSpawnInterval);
    }

    public int GetDynamicIncrementDecisionThreshold()
    {
        float baseIncrement = defaultIncrementDecisionThreshold;

        float speedFactor = currentPlatformSpeed / defaultPlatformSpeed;
        float scoreFactor = currentScoreRate / defaultScoreRate;

        float dynamicIncrement = baseIncrement * speedFactor * scoreFactor;

        return Mathf.CeilToInt(dynamicIncrement);
    }

    public void IncreaseDecisionThreshold()
    {
        int dynamicIncrement = GetDynamicIncrementDecisionThreshold();
        currentScoreDecisionThreshold += dynamicIncrement;
    }
}
