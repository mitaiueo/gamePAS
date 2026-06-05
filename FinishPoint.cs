using UnityEngine;
using UnityEngine.SceneManagement; // Wajib buat pindah level

public class FinishPoint : MonoBehaviour
{
    // Kamu bisa mengetikkan nama Level selanjutnya di Inspector nanti
    public string nextLevelName;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Cek apakah yang masuk ke rumah adalah Player
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Hore! Level Selesai!");

            // Pindah ke level selanjutnya
            Invoke("LoadNextLevel", 1f); // Kasih jeda 1 detik biar gak kaget
        }
    }

    void LoadNextLevel()
    {
        // Jika kamu belum punya Level 2, sementara kita load scene yang sama dulu saja
        // agar tidak error. Nanti tinggal diganti namanya di Inspector.
        SceneManager.LoadScene(nextLevelName);
    }
}