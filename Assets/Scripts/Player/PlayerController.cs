using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using DG.Tweening;

public class PlayerController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private GameObject playerOBJ;
    [SerializeField] private SpriteRenderer[] playerSprite;
    [SerializeField] private Image glideMeterImage;
    [SerializeField] private GameObject ghostPrefab;
    [SerializeField] private ParticleSystem fallSmokeVFX;

    [Header("Movement Configurations")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 7f;

    [Header("Glide Configurations")]
    [SerializeField] private CanvasGroup glideCanvasGroup;
    [SerializeField] private float glideMoveSpeed = 2f;
    [SerializeField] private float glideGravityScale = 0.5f;
    [SerializeField] private float glideDelay = 0.2f;

    [Header("Weapon Configurations")]
    [SerializeField] private Transform weaponPos;
    [SerializeField] private float weaponRecoilAngle = 15f;
    [SerializeField] private float weaponRecoilDuration = 0.1f;

    [Header("Shooting Configurations")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float bulletSpeed = 10f;
    [SerializeField] private float fireRate = 0.5f;
    [SerializeField] private float recoilStrength = 3f;
    [SerializeField] private float glideRecoilMultiplier = 2f;

    [Header("Misc  Configurations")]
    [SerializeField] private float fallRotSpeed = 5f;
    [SerializeField] private float normalGravityScale = 1f;
    [SerializeField] private float groundCheckRadius = 0.1f;
    [SerializeField] private LayerMask groundLayer;


    private Animator pAnimator;
    private CapsuleCollider2D pCapsuleCollider;
    private Material[] playerOBJMat;
    private Vector2 currentRecoil;
    private Vector2 targetRecoil;
    private bool isOnDecisionPlatform = false;
    private bool wasGliding = false;
    private bool hasSquashedAndStretched = false;
    private bool decisionTriggered = false;
    private bool isGrounded;
    private bool canPlayerMove = true;
    private bool isPlayerDead = false;
    private float flipSign = 1f;
    private float glideDelayCounter = 0f;
    private float lastMoveDir = 1f;
    private float platformVelocityY = 0f;
    private float currentGlideTime;
    private float lastFireTime = 0f;
    private float lastYVelocity;// for heavy fallin
    private int currentBullets = 0;
    private Rigidbody2D rb;
    private void OnEnable()
    {
        GameEvents.OnGameStart += EnablePlayerMove;
        // GameEvents.OnGameRestart += EnablePlayerMove;
        GameEvents.OnDecisionStart += DisablePlayerMove;
        GameEvents.OnContinueAttempt += EnablePlayerMove;
        GameEvents.OnPlayerHit += DisablePlayerMove;
        GameEvents.OnPlayerHit += DeathHandler;
        GameEvents.OnEnemyKill += ResetGlideCount;
    }

    private void OnDisable()
    {
        GameEvents.OnGameStart -= EnablePlayerMove;
        //GameEvents.OnGameRestart -= EnablePlayerMove;
        GameEvents.OnDecisionStart -= DisablePlayerMove;
        GameEvents.OnContinueAttempt -= EnablePlayerMove;
        GameEvents.OnPlayerHit -= DisablePlayerMove;
        GameEvents.OnPlayerHit -= DeathHandler;
        GameEvents.OnEnemyKill -= ResetGlideCount;
    }
    private void Awake()
    {
        pAnimator = GetComponent<Animator>();

        pCapsuleCollider = GetComponent<CapsuleCollider2D>();

        playerOBJMat = new Material[playerSprite.Length];

        for (int i = 0; i < playerSprite.Length; i++)
        {
            playerOBJMat[i] = playerSprite[i].material;
        }

        pCapsuleCollider.enabled = true;
    }
    private void Start()
    {
        isPlayerDead = false;
        rb = GetComponent<Rigidbody2D>();
        currentGlideTime = GameManager.Instance.maxGlideTime;

        rb.isKinematic = true;

        if (glideMeterImage != null)
            glideMeterImage.fillAmount = 1f;

        if (glideCanvasGroup != null)
            glideCanvasGroup.alpha = 0f;
    }

    private void Update()
    {
        if (canPlayerMove && GameManager.Instance.hasStarted)
        {
            rb.isKinematic = false;
            HandleMovement();
            HandleGlide();
            HandleShoot();
        }
        else if (!canPlayerMove && !isPlayerDead) //Added isPlayerDead so that its not wierd when he dies, also so that when the player cant move he doesnt slide
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        HandleFallRotation();
        HandleAnimation();
        UpdateGlideUI();
    }

    private void FixedUpdate()
    {
        currentRecoil = Vector2.Lerp(currentRecoil, Vector2.zero, Time.fixedDeltaTime * 10f);
        rb.linearVelocity = new Vector2(rb.linearVelocity.x + currentRecoil.x, rb.linearVelocity.y + currentRecoil.y);
        lastYVelocity = rb.linearVelocity.y;
    }

    private void HandleMovement()
    {
        float move = Input.GetAxisRaw("Horizontal");

        if (move > 0)
        {
            lastMoveDir = -1f;
            flipSign = -1f;
        }
        else if (move < 0)
        {
            lastMoveDir = 1f;
            flipSign = 1f;
        }

        // Apply the scale
        Vector3 currentScale = playerOBJ.transform.localScale;
        playerOBJ.transform.localScale = new Vector3(Mathf.Abs(currentScale.x) * flipSign, currentScale.y, currentScale.z);

        if (!isGrounded && Input.GetKey(KeyCode.Space))
        {
            if (move == 0)
                rb.linearVelocity = new Vector2(Mathf.Lerp(rb.linearVelocity.x, 0, 0.1f), rb.linearVelocity.y);
            else
                rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, new Vector2(move * moveSpeed, rb.linearVelocity.y), 0.2f);
        }
        else
        {
            rb.linearVelocity = new Vector2(move * moveSpeed, rb.linearVelocity.y);
        }

        bool wasGrounded = isGrounded;
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            AudioManager.Instance.PlaySFX("Jump");
            HandleJump();
        }


        if (!isGrounded && rb.linearVelocity.y < -0.1f && wasGrounded)
        {
            SquashStretch(new Vector3(flipSign, 1f, 1f), new Vector3(flipSign, 1.2f, 1f), 0.1f);
        }
    }


    private void HandleJump()
    {

        VFXManager.Instance.PlayVFX("Jump_VFX", playerOBJ.transform.position, playerOBJ.transform.rotation);


        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce + platformVelocityY);

        glideDelayCounter = glideDelay;

        // Squash & stretch effect
        SquashStretch(Vector3.one, new Vector3(1.3f, 1.1f, 1f), 0.1f);
    }

    private void HandleGlide()
    {
        if (glideDelayCounter > 0)
            glideDelayCounter -= Time.deltaTime;

        bool isCurrentlyGliding =
            !isGrounded &&
            glideDelayCounter <= 0 &&
            Input.GetKey(KeyCode.Space) &&
            rb.linearVelocity.y < 0 &&
            currentGlideTime > 0f;

        if (isCurrentlyGliding && !wasGliding)
        {
            AudioManager.Instance.PlaySFX("Puff");
            VFXManager.Instance.PlayVFX("Puff_VFX", transform.position, transform.rotation);

            SquashStretch(Vector3.one, new Vector3(1.3f, 1.2f, 1f), 0.1f);
        }

        if (isCurrentlyGliding)
        {
            rb.gravityScale = glideGravityScale;

            float maxFallSpeed = -1f; 
            if (rb.linearVelocity.y < maxFallSpeed)
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, maxFallSpeed);

            currentGlideTime -= Time.deltaTime;

            float horizontalInput = Input.GetAxisRaw("Horizontal");
            rb.linearVelocity = new Vector2(horizontalInput * glideMoveSpeed, rb.linearVelocity.y);
        }
        else
        {
            rb.gravityScale = normalGravityScale;
        }

        wasGliding = isCurrentlyGliding;

        if (isGrounded)
        {
            rb.gravityScale = normalGravityScale;
            currentGlideTime = GameManager.Instance.maxGlideTime;
        }
    }



    private void HandleAnimation()
    {
        if (pAnimator == null) return;

        float move = Input.GetAxisRaw("Horizontal");
        bool isMoving = Mathf.Abs(move) > 0.1f;
        bool isAirborne = !isGrounded;
        bool isGliding = IsGliding();

        pAnimator.SetBool("isMoving", isMoving);
        pAnimator.SetBool("isAirborne", isAirborne);
        pAnimator.SetBool("isPuff", isGliding);
        pAnimator.SetBool("isDead", isPlayerDead);

        if (rb.linearVelocity.y < -15f)
        {
            if (!fallSmokeVFX.isPlaying)
                fallSmokeVFX.Play();
        }
        else
        {
            if (fallSmokeVFX.isPlaying)
                fallSmokeVFX.Stop();
        }
    }

    private void UpdateGlideUI()
    {
        if (glideMeterImage != null)
        {
            glideMeterImage.fillAmount = currentGlideTime / GameManager.Instance.maxGlideTime;
        }

        if (glideCanvasGroup != null)
        {
            float targetAlpha = currentGlideTime >= GameManager.Instance.maxGlideTime ? 0f : 1f;
            glideCanvasGroup.alpha = Mathf.Lerp(glideCanvasGroup.alpha, targetAlpha, Time.deltaTime * 20f);
        }
    }

    private void ResetGlideCount()
    {
        currentGlideTime = GameManager.Instance.maxGlideTime;
        glideDelayCounter = glideDelay;
        UpdateGlideUI();
    }

    private void HandleShoot()
    {
        if (Input.GetKeyDown(KeyCode.J) && Time.time >= lastFireTime)
        {
            Vector2 shootDirection = (lastMoveDir < 0) ? Vector2.right : Vector2.left;

            if (currentBullets < GameManager.Instance.maxBullets || GameManager.Instance.hasInfiniteBullets)
            {
                Shoot(shootDirection);
                lastFireTime = Time.time + fireRate;
            }
        }
    }


    private void Shoot(Vector2 direction)
    {
        if (bulletPrefab == null || firePoint == null) return;

        AudioManager.Instance.PlaySFX("Fireball_Shoot");
        GameEvents.EventPlayerShoot();

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();

        BulletController bc = bullet.GetComponent<BulletController>();
        if (bc != null)
        {
            if (lastMoveDir < 0)
                bc.FlipImageY();
        }

        if (bulletRb != null)
        {
            Vector2 platformVelocity = Vector2.up * GameManager.Instance.currentPlatformSpeed;

            if (isGrounded)
                bulletRb.linearVelocity = direction.normalized * bulletSpeed + platformVelocity;
            else
                bulletRb.linearVelocity = direction.normalized * bulletSpeed;
        }

        if (bulletRb != null)
        {
            Vector2 platformVelocity = Vector2.up * GameManager.Instance.currentPlatformSpeed;

            if (isGrounded)
            {
                bulletRb.linearVelocity = direction.normalized * bulletSpeed + platformVelocity;
            }
            else
            {
                bulletRb.linearVelocity = direction.normalized * bulletSpeed;
            }
        }

        if (weaponPos != null)
        {
            float dirSign = Mathf.Sign(direction.x);
            float targetAngle = -weaponRecoilAngle * dirSign;
            weaponPos.DORotate(weaponPos.localEulerAngles + new Vector3(0, 0, targetAngle), weaponRecoilDuration / 2f)
                .SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    weaponPos.DORotate(Vector3.zero, weaponRecoilDuration / 2f).SetEase(Ease.InQuad);
                });
        }

        ApplyRecoil(direction);

        currentBullets++;

        Destroy(bullet, 3f);
        StartCoroutine(BulletDestroyedAfterTime(GameManager.Instance.bulletDestroyedAfterTime));
    }

    public void ApplyRecoil(Vector2 dir)
    {
        float strength = recoilStrength;
        if (IsGliding())
            strength *= glideRecoilMultiplier;
        currentRecoil += -dir.normalized * strength;
    }

    private IEnumerator BulletDestroyedAfterTime(float time)
    {
        yield return new WaitForSeconds(time);
        currentBullets = Mathf.Max(0, currentBullets - 1);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Platform"))
        {
            SquashStretch(Vector3.one, new Vector3(1.3f, 1.2f, 1f), 0.1f);
        }


        if (collision.gameObject.CompareTag("FlyingEnemy"))
        {
            ResetGlideCount();
        }
        if (collision.gameObject.CompareTag("DecisionPlatform") && !decisionTriggered &&
            GameManager.Instance.currentScore >= GameManager.Instance.currentScoreDecisionThreshold)
        {
            isOnDecisionPlatform = true;


            Vector3 euler = playerOBJ.transform.rotation.eulerAngles;
            euler.z = 0f;
            playerOBJ.transform.rotation = Quaternion.Euler(euler);


            decisionTriggered = true;
            GameEvents.EventDecisionStart();

        }

        if (collision.gameObject.CompareTag("Platform") ||
           collision.gameObject.CompareTag("DecisionPlatform") ||
           collision.gameObject.CompareTag("FlyingEnemy") ||
            collision.gameObject.CompareTag("GroundEnemy"))
        {
            if (lastYVelocity < -15f)
            {
                AudioManager.Instance.PlaySFX("Land");
            }

            if (lastYVelocity < -25f)
            {
                GameEvents.EventPlayerHeavyFall();
                StartCoroutine(InitiateHitEffect());
                VFXManager.Instance.PlayVFX("Land_VFX", playerOBJ.transform.position, playerOBJ.transform.rotation);
                SquashStretch(Vector3.one, new Vector3(1.3f, 1.2f, 1f), 0.1f);
                hasSquashedAndStretched = true;
            }

        }

    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        // Keep this only if you need platform velocity updates every frame
        if (collision.gameObject.CompareTag("Platform"))
            platformVelocityY = GameManager.Instance.currentPlatformSpeed;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Platform"))
            platformVelocityY = 0f;
        hasSquashedAndStretched = false;

        if (collision.gameObject.CompareTag("DecisionPlatform") && decisionTriggered)
        {
            isOnDecisionPlatform = false;
            decisionTriggered = false;
        }
    }


    private bool IsGliding()
    {
        return !isGrounded &&
               Input.GetKey(KeyCode.Space) &&
               rb.linearVelocity.y < 0 &&
               currentGlideTime > 0f;
    }

    private void EnablePlayerMove() => canPlayerMove = true;
    private void DisablePlayerMove() => canPlayerMove = false;


    #region Juice

    private void DeathHandler()
    {
        StartCoroutine(DeathFlow());
    }

    private IEnumerator DeathFlow()
    {
        GameEvents.EventPlayerDeath();
        isPlayerDead = true;
        SpawnGhost();
        HandleJump();
        pCapsuleCollider.enabled = false;

        StartCoroutine(InitiateHitEffect());
        SquashStretch(Vector3.one, new Vector3(1.3f, 1.2f, 1f), 0.1f);

        // Greyscale
        for (int i = 0; i < playerOBJMat.Length; i++)
            playerOBJMat[i].SetFloat("_GreyscaleBlend", 1);

        VFXManager.Instance.PlayVFX("Hit_VFX",
            playerOBJ.transform.position,
            playerOBJ.transform.rotation);

        float freezeDuration = 0.1f;
        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(freezeDuration);
        Time.timeScale = 1f;

        yield return new WaitForSeconds(1.5f);

        GameEvents.EventGameOver();
    }
    private void HandleFallRotation()
    {
        if (isOnDecisionPlatform)
            return;

        float move = Input.GetAxisRaw("Horizontal");

        if (move > 0)
            lastMoveDir = -1f;
        else if (move < 0)
            lastMoveDir = 1f;

        // Spin during jump AND fall (as long as not gliding)
        if (!isGrounded && !Input.GetKey(KeyCode.Space))
        {
            playerOBJ.transform.Rotate(
                0f,
                0f,
                360f * lastMoveDir * Time.deltaTime * fallRotSpeed
            );
        }
        else if (!isGrounded && Input.GetKey(KeyCode.Space))
        {
            // Gliding
            playerOBJ.transform.rotation = Quaternion.Lerp(
                playerOBJ.transform.rotation,
                Quaternion.identity,
                Time.deltaTime * 8f
            );
        }
        else if (isGrounded)
        {
            // Landing
            playerOBJ.transform.rotation = Quaternion.Lerp(
                playerOBJ.transform.rotation,
                Quaternion.identity,
                Time.deltaTime * 90f
            );
        }
    }


    private void SquashStretch(Vector3 originalScale, Vector3 targetScale, float duration)
    {
        originalScale.x = Mathf.Abs(originalScale.x) * flipSign;
        targetScale.x = Mathf.Abs(targetScale.x) * flipSign;

        playerOBJ.transform.DOScale(targetScale, duration).SetEase(Ease.OutQuad).OnComplete(() =>
        {
            playerOBJ.transform.DOScale(originalScale, duration).SetEase(Ease.OutQuad);
        });
    }

    private IEnumerator InitiateHitEffect()
    {
        float duration = 0.2f;
        float halfDuration = duration / 2f;
        float elapsed = 0f;

        //increase glow
        while (elapsed < halfDuration)
        {
            float t = elapsed / halfDuration;
            float value = Mathf.Lerp(0f, 0.5f, t);


            for (int i = 0; i < playerOBJMat.Length; i++)
            {
                playerOBJMat[i].SetFloat("_HitEffectBlend", value);
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        //decrease glow
        elapsed = 0f;
        while (elapsed < halfDuration)
        {
            float t = elapsed / halfDuration;
            float value = Mathf.Lerp(0.5f, 0f, t);

            for (int i = 0; i < playerOBJMat.Length; i++)
            {
                playerOBJMat[i].SetFloat("_HitEffectBlend", value);
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        for (int i = 0; i < playerOBJMat.Length; i++)
        {
            playerOBJMat[i].SetFloat("_HitEffectBlend", 0f);
        }
    }

    private void SpawnGhost()
    {
        if (ghostPrefab == null) return;

        GameObject ghost = Instantiate(ghostPrefab, playerOBJ.transform.position, Quaternion.identity);
        ghost.transform.localScale = new Vector3(flipSign, 1f, 1f);
        float riseDistance = 3f;
        float baseSpeed = 0.2f;

        void Rise()
        {
            float speed = Mathf.Max(0.1f, GameManager.Instance.currentPlatformSpeed);
            float duration = riseDistance / (speed * baseSpeed);

            ghost.transform.DOMoveY(
                ghost.transform.position.y + riseDistance,
                duration
            )
            .SetEase(Ease.Linear)
            .OnComplete(Rise);
        }

        Rise();
    }


    #endregion

    public void ResetState()
    {
        for (int i = 0; i < playerOBJMat.Length; i++)
        {
            playerOBJMat[i].SetFloat("_GreyscaleBlend", 0);
        }
        decisionTriggered = false;
    }


}
