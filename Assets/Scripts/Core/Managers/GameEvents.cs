using UnityEngine;
using System;

public class GameEvents : MonoBehaviour
{
    public static event Action OnGameStart;
    public static event Action OnGameOver;
    public static event Action OnGameRestart;
    public static event Action OnGameHome;

    public static event Action OnEnemyKill;
    public static event Action OnEnemyCollide;
    public static event Action OnDecisionStart;

    public static event Action OnPlayerDeath;
    public static event Action OnPlayerShoot;
    public static event Action OnPlayerHit;
    public static event Action OnPlayerHeavyFall;

    public static event Action OnContinueAttempt;
    public static event Action OnGiveUp;
    public static void EventGameStart()
    {
        OnGameStart?.Invoke();
    }
    public static void EventGameOver()
    {
        OnGameOver?.Invoke();
    }
    public static void EventGameRestart()
    {
        OnGameRestart?.Invoke();
    }
    public static void EventGameHome()
    {
        OnGameHome?.Invoke();
    }
    public static void EventEnemyKill()
    {
        OnEnemyKill?.Invoke();
    }
    public static void EventEnemyCollide()
    {
        OnEnemyCollide?.Invoke();
    }

    public static void EventDecisionStart()
    {
        OnDecisionStart?.Invoke();
    }

    public static void EventContinueAttempt()
    {
        OnContinueAttempt?.Invoke();
    }

    public static void EventGiveUp()
    {
        OnGiveUp?.Invoke();
    }
    public static void EventPlayerDeath()
    {
        OnPlayerDeath?.Invoke();
    }
    public static void EventPlayerShoot()
    {
        OnPlayerShoot?.Invoke();
    }

    public static void EventPlayerHit()
    {
        OnPlayerHit?.Invoke();
    }

    public static void EventPlayerHeavyFall()
    {
        OnPlayerHeavyFall?.Invoke();
    }

}
