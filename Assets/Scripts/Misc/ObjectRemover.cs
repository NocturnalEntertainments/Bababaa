using UnityEngine;

public class ObjectRemover : MonoBehaviour
{
   private void OnTriggerEnter2D(Collider2D other)
   {
       Destroy(other.gameObject);    
   }
}
