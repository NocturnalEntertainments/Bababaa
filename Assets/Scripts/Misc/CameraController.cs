using UnityEngine;
using DG.Tweening;

[System.Serializable]
public class CameraShakeSettings
{
    public float duration = 0.3f;
    public float strength = 0.5f;
    public int vibrato = 10;
    public float randomness = 90f;
}

public class CameraController : MonoBehaviour
{
    [SerializeField] private CameraShakeSettings gameOverShake;
    [SerializeField] private CameraShakeSettings enemyKillShake;
    [SerializeField] private CameraShakeSettings enemyCollideShake;
    [SerializeField] private CameraShakeSettings giveUpShake;
    [SerializeField] private CameraShakeSettings continueAttemptShake;
    [SerializeField] private CameraShakeSettings playerHitShake;
    [SerializeField] private CameraShakeSettings playerShootShake;
    [SerializeField] private CameraShakeSettings playerHeavyFallShake;

    private Vector3 originalPos;

    private void OnEnable()
    {
        GameEvents.OnGameOver += ShakeGameOver;
        GameEvents.OnEnemyKill += ShakeEnemyKill;
        GameEvents.OnEnemyCollide += ShakeEnemyCollide;
        GameEvents.OnGiveUp += ShakeGiveUp;
        GameEvents.OnContinueAttempt += ShakeContinueAttempt;
        GameEvents.OnPlayerShoot += ShakePlayerShoot;
        GameEvents.OnPlayerHit += ShakePlayerHit;
        GameEvents.OnPlayerHeavyFall += ShakePlayerHeavyFall;

    }

    private void OnDisable()
    {
        GameEvents.OnGameOver -= ShakeGameOver;
        GameEvents.OnEnemyKill -= ShakeEnemyKill;
        GameEvents.OnEnemyCollide -= ShakeEnemyCollide;
        GameEvents.OnGiveUp -= ShakeGiveUp;
        GameEvents.OnContinueAttempt -= ShakeContinueAttempt;
        GameEvents.OnPlayerShoot -= ShakePlayerShoot;
        GameEvents.OnPlayerHit -= ShakePlayerHit;
        GameEvents.OnPlayerHeavyFall -= ShakePlayerHeavyFall;
    }

    private void Awake()
    {
        originalPos = transform.localPosition;
    }

    private void ShakeGameOver() => ShakeCamera(gameOverShake, true);
    private void ShakeEnemyKill() => ShakeCamera(enemyKillShake, false);
    private void ShakeEnemyCollide() => ShakeCamera(enemyCollideShake, false);
    private void ShakeGiveUp() => ShakeCamera(giveUpShake, true);
    private void ShakeContinueAttempt() => ShakeCamera(continueAttemptShake, true);
    private void ShakePlayerShoot() => ShakeCamera(playerShootShake, false);
    private void ShakePlayerHit() => ShakeCamera(playerHitShake, true);
    private void ShakePlayerHeavyFall() => ShakeCamera(playerHeavyFallShake, true);

    private void ShakeCamera(CameraShakeSettings settings, bool playSfx)
    {
        if (playSfx)
        {
            AudioManager.Instance.PlaySFX("Shake");
        }

        if (settings == null)
        {
            Debug.LogWarning("Shake settings not assigned!");
            return;
        }

        transform.localPosition = originalPos;
        transform.DOShakePosition(settings.duration, settings.strength, settings.vibrato, settings.randomness)
                 .OnComplete(() => transform.localPosition = originalPos);
    }
}
