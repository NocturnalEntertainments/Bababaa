using System.Collections.Generic;
using UnityEngine;

public class EnvironmentController : MonoBehaviour
{
    [Header("Object Configuration")]
    [SerializeField] private GameObject environmentOBJ;
    [SerializeField] private bool isPlatform;

    [Header("Color Change Speed")]
    [SerializeField] private float colorChangeSpeed = 1f;

    [Header("Texture Scroll Speed Settings")]
    [SerializeField] private float scrollSpeedMultiplier = 0.1f;

    private SpriteRenderer spriteRenderer;
    private List<ScoreColorStep> scoreColorSteps => GameManager.Instance.scoreColorSteps;
    private Dictionary<int, Color> scoreColorDict = new Dictionary<int, Color>();
    private Color currentTargetColor;
    private int lastThreshold = 0;
    private bool stopScrolling = false;

    private Vector2 textureOffset = Vector2.zero;
    private void OnEnable()
    {
        StopScrolling();
        GameEvents.OnGameOver += StopScrolling;
        GameEvents.OnPlayerDeath += StopScrolling;
    }

    private void OnDisable()
    {
        GameEvents.OnGameOver -= StopScrolling;
        GameEvents.OnPlayerDeath -= StopScrolling;
    }

    private void Start()
    {
        if (environmentOBJ == null)
            environmentOBJ = gameObject;

        spriteRenderer = environmentOBJ.GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogWarning("No SpriteRenderer found on the environment object.");
            return;
        }

        // Initialize color to white
        currentTargetColor = Color.white;
        spriteRenderer.color = currentTargetColor;
        stopScrolling = false;
        lastThreshold = 0;
    }


    private void Update()
    {
        if (spriteRenderer == null) return;

        float score = GameManager.Instance.currentScore;
        Color targetColor = Color.white;

        foreach (var step in scoreColorSteps)
        {
            if (score >= step.minScore && score <= step.maxScore)
            {
                targetColor = step.Evaluate(score);
                break;
            }
        }

        currentTargetColor = Color.Lerp(currentTargetColor, targetColor, Time.deltaTime * colorChangeSpeed);
        spriteRenderer.color = currentTargetColor;

        if (!isPlatform && spriteRenderer.sprite != null && GameManager.Instance.hasStarted)
        {
            float scrollSpeed = stopScrolling ? 0f : GameManager.Instance.currentPlatformSpeed * scrollSpeedMultiplier;
            textureOffset.y += scrollSpeed * Time.deltaTime;
            spriteRenderer.material.mainTextureOffset = textureOffset;
        }
    }

    private void StopScrolling()
    {
        if (spriteRenderer == null) return; 

        stopScrolling = true;
        textureOffset = spriteRenderer.material.mainTextureOffset;
    }
}
