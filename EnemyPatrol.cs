using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    // Ini fungsi utama untuk mendeteksi tabrakan sensor (Trigger)
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Memeriksa apakah objek yang menabrak memiliki Tag "Player"
        if (collision.CompareTag("Player"))
        {
            // Melapor ke GameManager untuk mengurangi HP si rubah sebanyak 1
            GameManager.instance.TakeDamage(1);
        }
    }
}