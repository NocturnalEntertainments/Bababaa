using UnityEngine;
using System;

public class ComboManager : MonoBehaviour
{
    public static ComboManager Instance;

    [Header("Combo Settings")]
    public float comboResetTime = 2f;
    public float comboMultiplierIncrease = 0.5f;
    public float timerRefillAmount = 0.25f;
    public int maxComboCount = 5;

    [Header("Current Combo State")]
    public int currentComboCount = 0;
    public float currentMultiplier = 1f;

    private float lastKillTime = 0f;

    public event Action<float> OnComboUpdated;

    private bool isPaused = false;
    private float pausedTimeOffset = 0f;
    private void OnEnable()
    {
        GameEvents.OnGameRestart += ResetCombo;
        GameEvents.OnEnemyKill += AddKill;
        GameEvents.OnDecisionStart += PauseCombo;
        GameEvents.OnContinueAttempt += ResumeCombo;
        GameEvents.OnGiveUp += ResumeCombo;
    }

    private void OnDisable()
    {
        GameEvents.OnGameRestart -= ResetCombo;
        GameEvents.OnEnemyKill -= AddKill;
        GameEvents.OnDecisionStart -= PauseCombo;
        GameEvents.OnContinueAttempt -= ResumeCombo;
        GameEvents.OnGiveUp -= ResumeCombo;
    }
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Update()
    {
        if (isPaused) return;

        if (currentComboCount > 0 && Time.time - lastKillTime > comboResetTime)
        {
            ResetCombo();
        }
    }

    public void AddKill()
    {
        if (Time.time - lastKillTime <= comboResetTime)
        {
            currentComboCount++;
        }
        else
        {
            currentComboCount = 1;
        }

        currentComboCount = Mathf.Min(currentComboCount, maxComboCount);
        currentMultiplier = 1f + (currentComboCount - 1) * comboMultiplierIncrease;
        lastKillTime = Time.time;

        OnComboUpdated?.Invoke(currentMultiplier);
        Debug.Log($"Combo: {currentComboCount} | Multiplier: {currentMultiplier}");
    }

    public float ApplyMultiplier(float baseScore)
    {
        return baseScore * currentMultiplier;
    }

    private void ResetCombo()
    {
        currentComboCount = 0;
        currentMultiplier = 1f;
        Debug.Log("Combo Reset");
        OnComboUpdated?.Invoke(currentMultiplier);
    }

    public void PauseCombo()
    {
        if (isPaused) return;
        isPaused = true;

        pausedTimeOffset = Time.time - lastKillTime;

        UIManager.Instance?.PauseComboUI();
    }
    public void ResumeCombo()
    {
        if (!isPaused) return;
        isPaused = false;

        lastKillTime = Time.time - pausedTimeOffset;

        UIManager.Instance?.ResumeComboUI();
    }
}