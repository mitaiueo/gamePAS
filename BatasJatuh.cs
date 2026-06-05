using UnityEngine;

public class BatasJatuh : MonoBehaviour
{
    private Vector3 posisiAwal;

    // Ini variabel yang akan memunculkan kolom di Inspector
    public Transform player;

    void Start()
    {
        if (player != null)
        {
            posisiAwal = player.position;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform == player)
        {
            player.position = posisiAwal;

            Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
            }
        }
    }
}