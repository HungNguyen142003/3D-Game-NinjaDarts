using UnityEngine;

public class OutOfBounds : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Throwable")) 
        {
            FindObjectOfType<GameManager>().GameOver();
            Destroy(other.gameObject);
        }
    }
}
