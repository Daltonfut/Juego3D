using UnityEngine;

public class bala : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
      
        if (collision.gameObject.CompareTag("zombie"))
        {
            Destroy(collision.gameObject); 
            Destroy(gameObject);          
        }
        else
        {
           
            Destroy(gameObject);
        }
    }
}
