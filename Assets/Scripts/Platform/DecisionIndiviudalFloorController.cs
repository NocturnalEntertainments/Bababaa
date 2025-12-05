using UnityEngine;

public class DecisionIndividualFloorController : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool canMove;
    private bool isChosen;

    public bool IsChosen => isChosen;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        GameEvents.OnContinueAttempt += EnableMovement;
    }

    private void OnDisable()
    {
        GameEvents.OnContinueAttempt -= EnableMovement;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            isChosen = true;
        }
    }

    private void Update()
    {
        if (canMove && isChosen && rb != null && !GameManager.Instance.isGameOver && GameManager.Instance.hasStarted)
        {
            rb.isKinematic = true;          
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            rb.linearVelocity = Vector2.zero;     
 
            transform.position += Vector3.up * GameManager.Instance.currentPlatformSpeed * Time.deltaTime;
        }
    }

    private void EnableMovement()
    {
        canMove = true;
    }

    public void ResetFloor()
    {
        canMove = false;
        isChosen = false;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.isKinematic = true;
            rb.constraints = RigidbodyConstraints2D.None;
        }
    }
}
