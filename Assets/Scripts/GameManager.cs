using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Nếu chưa có TextMeshPro: Window > TextMeshPro > Import TMP Essential Resources

// Gắn vào 1 GameObject rỗng tên "GameManager" trong scene
// Yêu cầu GameObject này có thêm 1 AudioSource (để phát âm thanh ghi điểm)
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("UI References (kéo từ Hierarchy vào)")]
    public TextMeshProUGUI scoreText;
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI highScoreText;

    [Header("Get Ready (kéo từ Hierarchy vào)")]
    public GameObject getReadyPanel;   // Panel chứa chữ "Get Ready" + icon tap
    public PipeSpawner pipeSpawner;    // Kéo GameObject PipeSpawner vào đây

    [Header("Sound")]
    public AudioClip scoreSound;
    private AudioSource audioSource;

    private int score = 0;
    private bool isGameOver = false;

    void Awake()
    {
        // Singleton đơn giản để các script khác gọi GameManager.Instance
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        Time.timeScale = 1f;
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        // Lúc mới vào: hiện "Get Ready", chưa cho ống sinh ra
        if (getReadyPanel != null)
            getReadyPanel.SetActive(true);
        if (pipeSpawner != null)
            pipeSpawner.enabled = false;

        UpdateScoreText();
    }

    // Được BirdController gọi ngay lần tap/click/Space đầu tiên
    public void StartGame()
    {
        if (getReadyPanel != null)
            getReadyPanel.SetActive(false);
        if (pipeSpawner != null)
            pipeSpawner.enabled = true;
    }

    // Cho các script khác (PipeSpawner) đọc điểm hiện tại để tính biome/độ khó
    public int GetScore()
    {
        return score;
    }

    public void AddScore()
    {
        if (isGameOver) return;

        score++;
        UpdateScoreText();

        if (scoreSound != null && audioSource != null)
            audioSource.PlayOneShot(scoreSound);
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = score.ToString();
    }

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            if (finalScoreText != null) finalScoreText.text = "Diem: " + score;
            if (highScoreText != null) highScoreText.text = "Ky luc: " + highScore;
        }

        // Dừng toàn bộ chuyển động (chim, ống, spawner) vì tất cả đều dùng Time.deltaTime
        Time.timeScale = 0f;
    }

    // Gọi hàm này từ nút Restart trên UI (OnClick trong Inspector)
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}