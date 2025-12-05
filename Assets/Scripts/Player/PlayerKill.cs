using UnityEngine;

public class PlayerKill : MonoBehaviour
{
    [SerializeField] private bool hitGameOver;
    [SerializeField] private bool hitPlayerHit;
    [SerializeField] private bool isWolf = false;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && GameManager.Instance.hasStarted)
        {
            if (hitGameOver)
            {
                GameEvents.EventGameOver();
            }
            else if (hitPlayerHit)
            {
                if (isWolf)
                {
                    AudioManager.Instance.PlaySFX("Wolf_Bite");
                }
                
                GameEvents.EventPlayerHit();
            }
        }
    }
}
