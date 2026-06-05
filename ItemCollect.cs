using UnityEngine;

public class ItemCollect : MonoBehaviour
{
    public int scoreValue = 10;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Panggil fungsi AddScore di GameManager
            GameManager.instance.AddScore(scoreValue);

            // Efek suara atau partikel bisa di sini
            Destroy(gameObject); // Ceri hilang setelah diambil
        }
    }
}