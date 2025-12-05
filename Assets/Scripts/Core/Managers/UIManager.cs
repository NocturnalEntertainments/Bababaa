using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Main Menu References")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;

    [Header("Gameplay References")]
    [SerializeField] private GameObject gameplayPanel;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI currentHighScoreText;
    [SerializeField] private GameObject comboPanel;
    [SerializeField] private TextMeshProUGUI comboText;
    [SerializeField] private Image comboTimerBar;

    [Header("GameOver References")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI totalScoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private Button[] restartButton;
    [SerializeField] private Button[] homeButton;

    [Header("Audio Toggles")]
    [SerializeField] private Toggle sfxToggle;
    [SerializeField] private Toggle musicToggle;

    [Header("Decision References")]
    [SerializeField] private GameObject decisionPanel;
    [SerializeField] private Button continueAttemptButton;
    [SerializeField] private Button giveUpButton;

    [Header("Pause References")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button closePauseButton;



    [Header("Combo Color Settings")]
    [SerializeField] private Gradient comboColorGradient;

    [Header("Mobile Controls")]
    [SerializeField] private Button moveLeftButton;
    [SerializeField] private Button moveRightButton;
    [SerializeField] private Button jumpButton;
    [SerializeField] private Button glideButton;
    [SerializeField] private Button shootButton;


    private Vector3 scoreOriginalScale;
    private Vector3 totalScoreOriginalScale;
    private Vector3 comboOriginalScale;
    private int displayScore;
    private bool isSFXOn = true;
    private bool isMusicOn = true;

    private void OnEnable()
    {
        GameEvents.OnGameHome += SetupCorrectPanels;
        GameEvents.OnGameStart += CloseMainMenuPanel;
        GameEvents.OnGameStart += OpenGameplayPanel;
        GameEvents.OnGameRestart += CloseGameOverPanel;
        GameEvents.OnGameRestart += SetupCorrectPanels;
        GameEvents.OnGameRestart += CloseDecisionPanel;
        GameEvents.OnGameOver += OpenGameOverPanel;
        GameEvents.OnGameOver += CloseGameplayPanel;
        GameEvents.OnDecisionStart += OpenDecisionPanel;

        if (restartButton != null)
        {
            foreach (var btn in restartButton)
                btn?.onClick.AddListener(OnRestartButtonClicked);
        }

        if (homeButton != null)
        {
            foreach (var btn in homeButton)
                btn?.onClick.AddListener(OnHomeButtonClicked);
        }

        if (continueAttemptButton != null)
            continueAttemptButton.onClick.AddListener(OnContinueAttemptButtonClicked);

        if (giveUpButton != null)
            giveUpButton.onClick.AddListener(OnGiveUpButtonClicked);

        if (playButton != null)
            playButton.onClick.AddListener(OnPlayButtonClicked);

        if (quitButton != null)
            quitButton.onClick.AddListener(OnQuitButtonClicked);

        if (closePauseButton != null)
            closePauseButton.onClick.AddListener(OnClosePauseButtonButtonClicked);


        if (ComboManager.Instance != null)
            ComboManager.Instance.OnComboUpdated += UpdateComboUI;

        // if (DeviceManager.Instance != null && DeviceManager.Instance.isMobileDevice)
        // {
        //     SetupMobileControls();
        // }


        SetupMobileControls();

    }

    private void OnDisable()
    {
        GameEvents.OnGameHome -= SetupCorrectPanels;
        GameEvents.OnGameStart -= CloseMainMenuPanel;
        GameEvents.OnGameStart -= OpenGameplayPanel;
        GameEvents.OnGameRestart -= CloseGameOverPanel;
        GameEvents.OnGameRestart -= SetupCorrectPanels;
        GameEvents.OnGameRestart -= CloseDecisionPanel;
        GameEvents.OnGameOver -= OpenGameOverPanel;
        GameEvents.OnGameOver -= CloseGameplayPanel;
        GameEvents.OnDecisionStart -= OpenDecisionPanel;

        if (restartButton != null)
        {
            foreach (var btn in restartButton)
                btn?.onClick.RemoveListener(OnRestartButtonClicked);
        }

        if (homeButton != null)
        {
            foreach (var btn in homeButton)
                btn?.onClick.RemoveListener(OnHomeButtonClicked);
        }

        if (continueAttemptButton != null)
            continueAttemptButton.onClick.RemoveListener(OnContinueAttemptButtonClicked);

        if (giveUpButton != null)
            giveUpButton.onClick.RemoveListener(OnGiveUpButtonClicked);

        if (playButton != null)
            playButton.onClick.RemoveListener(OnPlayButtonClicked);

        if (quitButton != null)
            quitButton.onClick.RemoveListener(OnQuitButtonClicked);

        if (closePauseButton != null)
            closePauseButton.onClick.RemoveListener(OnClosePauseButtonButtonClicked);

        if (ComboManager.Instance != null)
            ComboManager.Instance.OnComboUpdated -= UpdateComboUI;
    }
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        scoreOriginalScale = scoreText.transform.localScale;
        totalScoreOriginalScale = totalScoreText.transform.localScale;
        comboOriginalScale = comboText.transform.localScale;

        LoadAudioSettings();
        SetupCorrectPanels();
    }

    private void Update()
    {
        displayScore = Mathf.FloorToInt(GameManager.Instance.currentScore);
        scoreText.text = displayScore.ToString();
        currentHighScoreText.text = "Highscore: " + Mathf.FloorToInt(GameManager.Instance.highScore).ToString();
    }

    private void SetupMobileControls()
    {
        if (moveLeftButton != null)
        {
            moveLeftButton.onClick.AddListener(() => ControllerManager.Instance.SetMoveInput(-1f));
            moveLeftButton.onClick.AddListener(() => StartCoroutine(ResetMoveInputAfterFrame()));
        }
        if (moveRightButton != null)
        {
            moveRightButton.onClick.AddListener(() => ControllerManager.Instance.SetMoveInput(1f));
            moveRightButton.onClick.AddListener(() => StartCoroutine(ResetMoveInputAfterFrame()));
        }
        if (jumpButton != null)
            jumpButton.onClick.AddListener(() => ControllerManager.Instance.SetJumpPressed(true));

        if (glideButton != null)
            glideButton.onClick.AddListener(() => ControllerManager.Instance.SetGlideHeld(true));

        if (shootButton != null)
            shootButton.onClick.AddListener(() => ControllerManager.Instance.SetShootPressed(true));
    }

    private IEnumerator ResetMoveInputAfterFrame()
    {
        yield return null;
        ControllerManager.Instance.SetMoveInput(0f);
    }


    private void SetUpGameOverInfo()
    {
        int finalScore = Mathf.FloorToInt(GameManager.Instance.currentScore);
        int previousHighScore = Mathf.FloorToInt(GameManager.Instance.previousHighScore);
        int finalHighScore = Mathf.FloorToInt(GameManager.Instance.highScore);

        highScoreText.text = "Highscore: " + previousHighScore;

        StartCoroutine(CountScoreThenHighScore(finalScore, previousHighScore, finalHighScore));
    }

    #region Panels
    private void SetupCorrectPanels()
    {
        if (!GameManager.Instance.hasStarted)
        {
            OpenMainMenuPanel();
        }
        else
        {
            OpenGameplayPanel();
        }
    }
    //Open
    private void OpenMainMenuPanel()
    {
        mainMenuPanel.SetActive(true);
    }
    private void OpenGameplayPanel()
    {
        gameplayPanel.SetActive(true);

    }

    private void OpenGameOverPanel()
    {
        gameOverPanel.SetActive(true);
        SetUpGameOverInfo();
    }

    private void OpenDecisionPanel()
    {
        decisionPanel.SetActive(true);
    }

    //Being used by contoller manager
    public void OpenPausePanel()
    {
        pausePanel.SetActive(true);
    }


    //Close
    private void CloseMainMenuPanel()
    {
        mainMenuPanel.SetActive(false);
    }
    private void CloseGameplayPanel()
    {
        gameplayPanel.SetActive(false);
    }

    private void CloseGameOverPanel()
    {
        gameOverPanel.SetActive(false);
    }

    private void CloseDecisionPanel()
    {
        decisionPanel.SetActive(false);
    }

    //Being used by contoller manager
    public void ClosePausePanel()
    {
        pausePanel.SetActive(false);
    }

    #endregion


    #region Buttons

    private void OnRestartButtonClicked()
    {
        CloseDecisionPanel(); //close all panels
        CloseGameOverPanel();
        GameEvents.EventGameRestart();
    }

    private void OnHomeButtonClicked()
    {
        GameEvents.EventGameHome();
    }

    public void OnContinueAttemptButtonClicked()
    {
        CloseDecisionPanel(); //close all panels
        CloseGameOverPanel();
        GameEvents.EventContinueAttempt();
    }

    private void OnGiveUpButtonClicked()
    {
        CloseDecisionPanel(); //close all panels
        CloseGameOverPanel();
        GameEvents.EventGiveUp();
    }

    private void OnPlayButtonClicked()
    {
        GameEvents.EventGameStart();
    }

    private void OnQuitButtonClicked()
    {
        GameManager.Instance.QuitGame();
    }

    private void OnClosePauseButtonButtonClicked()
    {
        GameManager.Instance.UnpauseGame();
    }

    public void ToggleSFX(bool value)
    {
        isSFXOn = value;
        AudioManager.Instance.TurnDownAllSFX(isSFXOn ? 100f : 0f);
        SaveAudioSettings();
    }

    public void ToggleMusic(bool value)
    {
        isMusicOn = value;
        AudioManager.Instance.TurnDownAllMusic(isMusicOn ? 10f : 0f);
        SaveAudioSettings();
    }

    private void SaveAudioSettings()
    {
        PlayerPrefs.SetInt("SFXOn", isSFXOn ? 1 : 0);
        PlayerPrefs.SetInt("MusicOn", isMusicOn ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void LoadAudioSettings()
    {
        isSFXOn = PlayerPrefs.GetInt("SFXOn", 1) == 1;
        isMusicOn = PlayerPrefs.GetInt("MusicOn", 1) == 1;

        AudioManager.Instance.TurnDownAllSFX(isSFXOn ? 100f : 0f);
        AudioManager.Instance.TurnDownAllMusic(isMusicOn ? 10f : 0f);

        if (sfxToggle != null)
        {
            sfxToggle.SetIsOnWithoutNotify(isSFXOn);
            sfxToggle.onValueChanged.AddListener(ToggleSFX);
        }

        if (musicToggle != null)
        {
            musicToggle.SetIsOnWithoutNotify(isMusicOn);
            musicToggle.onValueChanged.AddListener(ToggleMusic);
        }
    }

    #endregion

    public void PopScoreText(float scaleUp = 1.5f, float duration = 0.2f)
    {
        if (scoreText == null) return;

        scoreText.transform.DOKill();
        scoreText.transform.localScale = scoreOriginalScale;
        Vector3 originalScale = scoreText.transform.localScale;
        scoreText.transform.DOScale(originalScale * scaleUp, duration).SetEase(Ease.OutSine)
            .OnComplete(() =>
            {
                scoreText.transform.DOScale(originalScale, duration).SetEase(Ease.InSine);
            });
    }

    public void PopTotalScoreText(float scaleUp = 2f, float duration = 0.2f)
    {
        if (totalScoreText == null) return;

        totalScoreText.transform.DOKill();
        totalScoreText.transform.localScale = totalScoreOriginalScale;
        Vector3 originalScale = totalScoreText.transform.localScale;
        totalScoreText.transform.DOScale(originalScale * scaleUp, duration).SetEase(Ease.OutSine)
            .OnComplete(() =>
            {
                totalScoreText.transform.DOScale(originalScale, duration).SetEase(Ease.InSine);
            });
    }

    private IEnumerator CountUpScore(TextMeshProUGUI text, int start, int end, float duration, string prefix)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            int currentValue = Mathf.RoundToInt(Mathf.Lerp(start, end, t));
            text.text = prefix + currentValue.ToString();
            yield return null;
        }

        text.text = prefix + end.ToString();
    }


    private IEnumerator CountScoreThenHighScore(int finalScore, int previousHighScore, int finalHighScore)
    {
        yield return StartCoroutine(CountUpScore(totalScoreText, 0, finalScore, 1f, "Score: "));

        if (finalScore > previousHighScore)
        {
            yield return StartCoroutine(CountUpScore(highScoreText, previousHighScore, finalHighScore, 1f, "Highscore: "));
        }
    }

    private void UpdateComboUI(float multiplier)
    {
        if (comboPanel == null || comboText == null || comboTimerBar == null)
            return;

        if (multiplier > 1f)
        {
            int combo = ComboManager.Instance.currentComboCount;
            int maxCombo = ComboManager.Instance.maxComboCount;

            float t = Mathf.Clamp01((float)combo / maxCombo);
            Color c = comboColorGradient.Evaluate(t);

            scoreText.DOColor(c, 0.2f);
            comboText.DOColor(c, 0.2f);

            comboPanel.SetActive(true);
            PopComboText();
            comboText.text = "x" + multiplier.ToString("F1");

            comboTimerBar.DOKill();

            float newFill = comboTimerBar.fillAmount + ComboManager.Instance.timerRefillAmount;
            comboTimerBar.fillAmount = Mathf.Clamp01(newFill);

            comboTimerBar.DOFillAmount(0f, ComboManager.Instance.comboResetTime).SetEase(Ease.Linear);
        }
        else
        {
            scoreText.DOColor(Color.white, 0.2f);
            comboText.DOColor(Color.white, 0.2f);

            comboPanel.SetActive(false);
        }
    }

    public void PopComboText(float scaleUp = 1.5f, float duration = 0.2f)
    {
        if (comboText == null) return;

        comboText.transform.DOKill();
        comboText.transform.localScale = comboOriginalScale;
        Vector3 originalScale = comboText.transform.localScale;
        comboText.transform.DOScale(originalScale * scaleUp, duration).SetEase(Ease.OutSine)
            .OnComplete(() =>
            {
                comboText.transform.DOScale(originalScale, duration).SetEase(Ease.InSine);
            });
    }

    public void PauseComboUI()
    {
        comboTimerBar?.DOPause();
    }

    public void ResumeComboUI()
    {
        comboTimerBar?.DOPlay();
    }
}
