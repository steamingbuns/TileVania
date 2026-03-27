using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [SerializeField] AudioClip pickupSFX;
    [SerializeField] int coinScore = 100;

    bool wasCollected = false;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !wasCollected)
        {
            wasCollected = true; // Prevent double collecting
            FindObjectOfType<GameSession>().UpdateScore(coinScore); // Add to points
            AudioSource.PlayClipAtPoint(pickupSFX, Camera.main.transform.position); // Play audio clip
            
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }
}
