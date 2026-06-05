using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject mainButtonsContainer; // Tempat tombol utama (Play, dll)
    public GameObject levelSelectPanel;     // Tempat tombol angka 1, 2, 3

    // Fungsi yang dipanggil saat tombol PLAY pertama kali diklik
    public void BukaPanelLevel()
    {
        if (levelSelectPanel != null && mainButtonsContainer != null)
        {
            levelSelectPanel.SetActive(true);       // Munculkan menu angka 1, 2, 3
            mainButtonsContainer.SetActive(false); // Sembunyikan 3 tombol utama biar gak numpuk
        }
    }

    // Fungsi untuk tombol silang (kembali ke menu utama)
    public void TutupPanelLevel()
    {
        if (levelSelectPanel != null && mainButtonsContainer != null)
        {
            levelSelectPanel.SetActive(false);     // Sembunyikan menu angka
            mainButtonsContainer.SetActive(true);  // Munculkan lagi 3 tombol utama
        }
    }

    // Fungsi untuk tombol angka 1, 2, 3 masuk ke level masing-masing
    public void LoadLevel(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}