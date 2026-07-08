using UnityEngine;

// Gắn vào GameObject rỗng "PipeSpawner" đặt ở rìa phải màn hình
public class PipeSpawner : MonoBehaviour
{
    [Header("Pipe theo Biome (kéo đúng thứ tự: Grass, Ice, Snow, Rock)")]
    public GameObject[] pipePrefabsByBiome = new GameObject[4];

    [Header("Ground theo Biome (kéo đúng thứ tự: Grass, Ice, Snow, Rock)")]
    public GameObject[] groundsByBiome = new GameObject[4];

    [Header("Biome")]
    public int scorePerBiome = 15; // Cứ mỗi 15 điểm thì đổi biome, hết Rock quay lại Grass

    [Header("Khoảng sinh ống")]
    public float minHeight = -2f;
    public float maxHeight = 2f;
    public float spawnInterval = 1.5f;     // Khoảng sinh ống lúc điểm = 0 (dễ nhất)
    public float minSpawnInterval = 0.9f;  // Khoảng sinh ống khi đạt độ khó tối đa

    [Header("Độ khó tăng dần theo ĐIỂM (không phải theo thời gian)")]
    public float pipeSpeed = 3f;           // Tốc độ ống lúc điểm = 0
    public float maxPipeSpeed = 6f;        // Tốc độ ống khi đạt độ khó tối đa
    public float difficultyMaxScore = 50f; // Đạt độ khó tối đa khi điểm chạm mốc này, sau đó giữ nguyên

    private float timer;
    private int currentBiomeIndex = -1; // -1 để chắc chắn lần đầu Update() sẽ set đúng biome ban đầu

    void OnEnable()
    {
        timer = 0f;
        currentBiomeIndex = -1;
        UpdateBiomeIfNeeded(); // Set đúng ground/biome ngay từ giây đầu (điểm = 0 -> Grass)
    }

    void Update()
    {
        UpdateBiomeIfNeeded();

        float t = GetDifficultyT();
        float currentInterval = Mathf.Lerp(spawnInterval, minSpawnInterval, t);

        // Dùng Time.deltaTime nên khi Time.timeScale = 0 (Game Over) spawner tự dừng theo
        timer += Time.deltaTime;

        if (timer >= currentInterval)
        {
            timer = 0f;
            SpawnPipe(t);
        }
    }

    // 0 = mới bắt đầu (dễ nhất), 1 = đạt độ khó tối đa (giữ nguyên từ đó trở đi)
    float GetDifficultyT()
    {
        int score = (GameManager.Instance != null) ? GameManager.Instance.GetScore() : 0;
        return Mathf.Clamp01(score / difficultyMaxScore);
    }

    // Biome lặp vòng: 0=Grass, 1=Ice, 2=Snow, 3=Rock, rồi quay lại 0=Grass sau mỗi "scorePerBiome" điểm
    int GetBiomeIndex()
    {
        int score = (GameManager.Instance != null) ? GameManager.Instance.GetScore() : 0;
        int biomeCount = 4;
        return (score / scorePerBiome) % biomeCount;
    }

    void UpdateBiomeIfNeeded()
    {
        int newIndex = GetBiomeIndex();
        if (newIndex == currentBiomeIndex) return; // Chưa đổi biome, khỏi làm gì thêm

        currentBiomeIndex = newIndex;

        // Chỉ bật đúng 1 Ground khớp biome hiện tại, tắt hết các Ground còn lại
        for (int i = 0; i < groundsByBiome.Length; i++)
        {
            if (groundsByBiome[i] != null)
                groundsByBiome[i].SetActive(i == currentBiomeIndex);
        }
    }

    void SpawnPipe(float difficultyT)
    {
        GameObject prefabToUse = pipePrefabsByBiome[currentBiomeIndex];
        if (prefabToUse == null) return; // Chưa kéo đủ 4 prefab vào Inspector thì bỏ qua, tránh lỗi

        float randomHeight = Random.Range(minHeight, maxHeight);
        Vector3 spawnPosition = new Vector3(transform.position.x, randomHeight, 0f);
        GameObject pipe = Instantiate(prefabToUse, spawnPosition, Quaternion.identity);

        // Ống mới sinh ra được gán tốc độ theo đúng độ khó tại thời điểm sinh;
        // ống đã sinh ra trước đó giữ nguyên tốc độ cũ, không bị tăng tốc giữa chừng
        PipeMover mover = pipe.GetComponent<PipeMover>();
        if (mover != null)
        {
            mover.moveSpeed = Mathf.Lerp(pipeSpeed, maxPipeSpeed, difficultyT);
        }
    }
}