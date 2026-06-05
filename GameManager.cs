using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; // Wajib buat restart scene/level

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Game Stats")]
    public int score = 0;
    public int currentHealth = 3; // Nyawa awal player saat main
    public int maxHealth = 3;

    [Header("UI Components")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI healthText;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }

    void Start()
    {
        currentHealth = maxHealth; // Setel nyawa penuh di awal game
        UpdateUI();
    }

    // Fungsi untuk menambah skor (dipanggil oleh Ceri)
    public void AddScore(int value)
    {
        score += value;
        UpdateUI();
    }

    // FUNGSI BARU: Untuk mengurangi nyawa (dipanggil oleh Katak)
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        UpdateUI();

        // Kalau nyawa habis (0 atau kurang), game otomatis restart
        if (currentHealth <= 0)
        {
            RestartGame();
        }
    }

    // Fungsi untuk memperbarui teks di layar UI
    void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
        if (healthText != null) healthText.text = "HP: " + currentHealth;
    }

    // Fungsi untuk mengulang level dari awal
    void RestartGame()
    {
        // Mengambil nama scene yang sedang aktif saat ini lalu di-load ulang
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}