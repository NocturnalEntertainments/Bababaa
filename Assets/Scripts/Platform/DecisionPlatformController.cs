// DecisionPlatformController.cs
using UnityEngine;
using System.Collections;

public class DecisionPlatformController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float moveDuration = 2f;

    [SerializeField] private GameObject[] floorsOBJ;

    private DecisionIndividualFloorController[] floorControllers;

    private void OnEnable()
    {
        GameEvents.OnContinueAttempt += MakeFloorsFall;
    }

    private void OnDisable()
    {
        GameEvents.OnContinueAttempt -= MakeFloorsFall;
    }

    private void Start()
    {
        floorControllers = new DecisionIndividualFloorController[floorsOBJ.Length];

        for (int i = 0; i < floorsOBJ.Length; i++)
        {
            floorControllers[i] = floorsOBJ[i].GetComponent<DecisionIndividualFloorController>();
            if (floorControllers[i] != null)
            {
                // make sure all floors start kinematic
                Rigidbody2D rb = floorsOBJ[i].GetComponent<Rigidbody2D>();
                if (rb != null) rb.isKinematic = true;
            }
        }

        StartCoroutine(MovePlatformTimer());
    }

    private IEnumerator MovePlatformTimer()
    {
        float elapsed = 0f;
        Vector3 startPos = transform.position;
        Vector3 targetPos = startPos + Vector3.up * moveSpeed * moveDuration;

        while (elapsed < moveDuration)
        {
            transform.position = Vector3.Lerp(startPos, targetPos, elapsed / moveDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = targetPos;
    }

    private void MakeFloorsFall()
    {
        AudioManager.Instance.PlaySFX("Platform_Break");
        for (int i = 0; i < floorControllers.Length; i++)
        {
            if (floorControllers[i] != null && !floorControllers[i].IsChosen)
            {
                Rigidbody2D rb = floorsOBJ[i].GetComponent<Rigidbody2D>();
                if (rb != null) rb.isKinematic = false; 
            }
        }
    }
}
