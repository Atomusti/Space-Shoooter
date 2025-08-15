using UnityEngine;

public class CoinTest : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Coin toplandý!");
            Destroy(gameObject);
        }
    }
}