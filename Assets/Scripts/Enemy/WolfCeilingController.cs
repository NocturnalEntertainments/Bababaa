using UnityEngine;

public class WolfCeilingController : MonoBehaviour
{
    [Header("Configurations")]
    [SerializeField] private float floatAmount = 0.5f;
    [SerializeField] private float floatDuration = 1f;
    [SerializeField] private float initialDownDuration = 3f;

    private Transform player;

    private Vector3 originalPosition;
    private bool isGoingDown = false;
    private bool initialDownPhase = true;
    private bool stopFollowing = false;
    private float initialDownTimer = 0f;
    private float floatTimer = 0f;


    private void OnEnable()
    {
        GameEvents.OnGameStart += StartInitialDown;
        GameEvents.OnPlayerDeath += StopFollowing;
        GameEvents.OnGameRestart += RunInitialDown;
        GameEvents.OnGiveUp += StartMoveDown;
        GameEvents.OnGameOver += StopMove;
    }

    private void OnDisable()
    {
        GameEvents.OnGameStart -= StartInitialDown;
        GameEvents.OnPlayerDeath -= StopFollowing;
        GameEvents.OnGameRestart -= RunInitialDown;
        GameEvents.OnGiveUp -= StartMoveDown;
        GameEvents.OnGameOver -= StopMove;
    }

    private void Start()
    {
        stopFollowing = false;

        originalPosition = transform.position;

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
            player = p.transform;
    }

    private void Update()
    {
        if (GameManager.Instance.hasStarted)
        {
            if (initialDownPhase)
            {
                RunInitialDown();
            }
            else if (isGoingDown)
            {
                GoDown();
            }
            else
            {
                FloatUpAndDown();
            }
        }

        if (player != null && !stopFollowing)
        {
            Vector3 pos = transform.position;
            pos.x = player.position.x;
            transform.position = pos;
        }
    }

    private void StartInitialDown()
    {
        initialDownTimer = 0f;
        initialDownPhase = true;
        isGoingDown = true;
    }

    private void RunInitialDown()
    {
        initialDownTimer += Time.deltaTime;

        transform.position += Vector3.down * GameManager.Instance.currentPlatformSpeed * Time.deltaTime;

        if (initialDownTimer >= initialDownDuration)
        {
            initialDownPhase = false;
            isGoingDown = false;
            originalPosition = transform.position;
            floatTimer = 0f;
        }
    }

    private void FloatUpAndDown()
    {
        floatTimer += Time.deltaTime;
        float newY = originalPosition.y + Mathf.Sin(floatTimer * Mathf.PI * 2 / floatDuration) * floatAmount;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    private void GoDown()
    {
        transform.position += Vector3.down * GameManager.Instance.currentPlatformSpeed * Time.deltaTime * 20f;
    }

    private void StopMove()
    {
        isGoingDown = false;
    }

    private void StartMoveDown()
    {
        isGoingDown = true;
    }

    private void StopFollowing()
    {
        stopFollowing = true;
    }
}
