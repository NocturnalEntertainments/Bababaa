using UnityEngine;

public class StompDetector : MonoBehaviour
{
    [SerializeField] private EnemyController enemy;
    private float platformVelocityY;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Rigidbody2D playerRb = other.GetComponent<Rigidbody2D>();
            if (playerRb != null && playerRb.linearVelocity.y <= 0)
            {
                enemy.TakeDamage();
                enemy.ForceDown(5f,-1f,0.5f);
                GameEvents.EventEnemyCollide();
                

                float currentPlatformSpeed = GameManager.Instance.currentPlatformSpeed;
                playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, 10f + currentPlatformSpeed);
            }
        }
    }
}
