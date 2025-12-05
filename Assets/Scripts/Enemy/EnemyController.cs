using TMPro; // Needed for TextMeshPro
using System.Collections;
using UnityEngine;
using DG.Tweening;

public class EnemyController : MonoBehaviour
{
    [Header("Main Configuration")]
    [SerializeField] private GameObject enemyOBJ;
    [SerializeField] private GameObject[] hitCollider;
    [SerializeField] private SpriteRenderer[] enemySpriteRenderer;
    [SerializeField] private float moveSpeed = 1.2f;
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private bool isGroundEnemy;
    [SerializeField] private float pointsToGive;
    [SerializeField] private float damageCooldown = 0.1f;

    [Header("Enemy Ground Configuration")]
    [SerializeField] private bool canTurn;
    [SerializeField] private float rotSpeed;

    [Header("Floating Text Configuration")]
    [SerializeField] private GameObject floatingTextPrefab;
    [SerializeField] private Vector3 floatOffset = new Vector3(-0.5f, 1.5f, 0f);
    [SerializeField] private float floatDuration = 1f;
    [SerializeField] private float popScale = 1.5f;

    private Rigidbody2D rb;
    private Material[] enemyOBJMat;
    private Transform[] wayPoints;
    private bool isStopMoving = false;
    private bool isTurn;
    private bool isTakingDamage;
    private int hitPoint;
    private int index;
    private void OnEnable()
    {
        GameEvents.OnGameOver += StopMoving;
        GameEvents.OnPlayerDeath += StopMoving;
    }

    private void OnDisable()
    {
        GameEvents.OnGameOver -= StopMoving;
        GameEvents.OnPlayerDeath -= StopMoving;
    }

    private void Awake()
    {
        enemyOBJMat = new Material[enemySpriteRenderer.Length];

        for (int i = 0; i < enemySpriteRenderer.Length; i++)
        {
            enemyOBJMat[i] = Instantiate(enemySpriteRenderer[i].material);
            enemySpriteRenderer[i].material = enemyOBJMat[i];
        }

        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        isStopMoving = false;
    }

    private void Update()
    {
        if (isGroundEnemy && !isStopMoving)
        {
            EnemyGroundHandle();

        }

        if (!isStopMoving && !isGroundEnemy)
        {
            transform.position += Vector3.up * GameManager.Instance.currentPlatformSpeed * Time.deltaTime;
        }
        else
        {
            transform.position += Vector3.zero;
        }

        if (transform.rotation.z != 0 && isGroundEnemy)
        {
            HitColliderDeactivate();
        }
        else
        {
            HitColliderActivate();
        }
    }

    private void EnemyGroundHandle()
    {
        transform.position = Vector2.MoveTowards(transform.position, wayPoints[index].position, moveSpeed * Time.deltaTime);

        if (isTurn && canTurn)
            TurnRotation();

        if (Vector2.Distance(transform.position, wayPoints[index].position) <= 0.05f)
        {
            index++;
            isTurn = true;
            if (index > wayPoints.Length - 1)
                index = 0;
        }
    }

    private void TurnRotation()
    {
        transform.rotation = Quaternion.RotateTowards(transform.rotation, wayPoints[index].rotation, rotSpeed * Time.deltaTime);
    }

    public void TakeDamage()
    {
        if (isTakingDamage) return;
        StartCoroutine(DamageRoutine());
    }

    private IEnumerator DamageRoutine()
    {
        AudioManager.Instance.PlaySFX("Enemy_Hit");
        isTakingDamage = true;

        hitPoint++;
        StartCoroutine(InitiateHitEffect());
        VFXManager.Instance.PlayVFX("Hit_VFX", enemyOBJ.transform.position, enemyOBJ.transform.rotation);
        SquashStretch(new Vector3(1.5f, 1.4f, 1f), 0.1f);

        if (hitPoint >= maxHealth)
        {
            StartCoroutine(InitiateHitEffect());
            StartCoroutine(DeathFlow());
        }


        yield return new WaitForSeconds(damageCooldown);
        isTakingDamage = false;
    }

    private IEnumerator DeathFlow()
    {
        AudioManager.Instance.PlaySFX("Enemy_Die");
        VFXManager.Instance.PlayVFX("Hit_VFX", enemyOBJ.transform.position, enemyOBJ.transform.rotation);
        yield return new WaitForSeconds(0.1f);
        SpawnFloatingText();
        GameEvents.EventEnemyKill();
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            TakeDamage();
            Destroy(other.gameObject);
        }
    }

    public void SetWayPoints(Transform[] chosenWayPoints)
    {
        wayPoints = new Transform[chosenWayPoints.Length];

        for (int i = 0; i < chosenWayPoints.Length; i++)
            wayPoints[i] = chosenWayPoints[i];

        index = 0;
    }

    private void StopMoving()
    {
        isStopMoving = true;
    }


    #region Juice
    private void SquashStretch(Vector3 targetScale, float duration)
    {
        Vector3 originalScale = enemyOBJ.transform.localScale;
        Vector3 finalTarget = new Vector3(originalScale.x, targetScale.y, targetScale.z);

        enemyOBJ.transform.DOScale(finalTarget, duration).SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                enemyOBJ.transform.DOScale(originalScale, duration).SetEase(Ease.OutQuad);
            });
    }

    private void HitColliderActivate()
    {
        for (int i = 0; i < hitCollider.Length; i++)
        {
            hitCollider[i].SetActive(true);
        }
    }


    private void HitColliderDeactivate()
    {
        for (int i = 0; i < hitCollider.Length; i++)
        {
            hitCollider[i].SetActive(false);
        }
    }


    private IEnumerator InitiateHitEffect()
    {
        float duration = 0.2f;
        float halfDuration = duration / 2f;
        float elapsed = 0f;

        while (elapsed < halfDuration)
        {
            float t = elapsed / halfDuration;
            float value = Mathf.Lerp(0f, 0.5f, t);

            for (int i = 0; i < enemyOBJMat.Length; i++)
            {
                enemyOBJMat[i].SetFloat("_HitEffectBlend", value);
            }


            elapsed += Time.deltaTime;
            yield return null;
        }

        elapsed = 0f;
        while (elapsed < halfDuration)
        {
            float t = elapsed / halfDuration;
            float value = Mathf.Lerp(0.5f, 0f, t);

            for (int i = 0; i < enemyOBJMat.Length; i++)
            {
                enemyOBJMat[i].SetFloat("_HitEffectBlend", value);
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        for (int i = 0; i < enemyOBJMat.Length; i++)
        {
            enemyOBJMat[i].SetFloat("_HitEffectBlend", 0f);
        }
    }


    private void SpawnFloatingText()
    {
        if (floatingTextPrefab == null) return;

        GameObject tmpGO = Instantiate(floatingTextPrefab, transform.position + floatOffset, Quaternion.identity);
        tmpGO.transform.SetParent(null);
        TextMeshPro tmp = tmpGO.GetComponentInChildren<TextMeshPro>();
        if (tmp == null) return;

        float finalPoints = ComboManager.Instance != null
            ? ComboManager.Instance.ApplyMultiplier(pointsToGive)
            : pointsToGive;

        tmp.text = finalPoints.ToString("0");
        tmp.transform.localScale = Vector3.zero;

        Vector3 targetPos = GameManager.Instance.scoreFloatDirectionTransform.position;

        Sequence seq = DOTween.Sequence();

        seq.Append(tmp.transform.DOScale(Vector3.one * popScale, 0.2f).SetEase(Ease.OutSine));
        seq.Append(tmp.transform.DOMove(targetPos, floatDuration).SetEase(Ease.OutSine));
        seq.AppendCallback(() =>
        {
            GameManager.Instance.AddScore(finalPoints);
            UIManager.Instance.PopScoreText();
        });

        seq.Append(tmp.DOFade(0f, 0.3f))
           .OnComplete(() =>
           {
               Destroy(tmpGO);
           });
    }

    public void ForceDown(float forceAmount, float xPush = 0f, float stopDuration = 0.5f)
    {
        if (rb == null) return;

        if (!isGroundEnemy)
        {
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(new Vector2(xPush, -Mathf.Abs(forceAmount)), ForceMode2D.Impulse);

            if (stopDuration > 0)
                StartCoroutine(StopMomentumAfterTime(stopDuration));
        }
    }

    private IEnumerator StopMomentumAfterTime(float duration)
    {
        float elapsed = 0f;
        Vector2 initialVelocity = rb.linearVelocity;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            rb.linearVelocity = Vector2.Lerp(initialVelocity, Vector2.zero, t);
            yield return null;
        }

        rb.linearVelocity = Vector2.zero;
    }

    #endregion
}
