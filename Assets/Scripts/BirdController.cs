using UnityEngine;
using UnityEngine.InputSystem; // Dùng Input System package (mới) thay vì UnityEngine.Input (cũ)

// Gắn script này vào GameObject "Bird"
// Yêu cầu Bird có: Rigidbody2D, Collider2D (Circle/PolygonCollider2D), AudioSource
// Yêu cầu project đã bật Input System: Edit > Project Settings > Player > Active Input Handling = "Input System Package (New)"
public class BirdController : MonoBehaviour
{
    [Header("Flap Settings")]
    public float flapForce = 5f;          // Lực bay lên mỗi lần nhấn
    public float maxRotationUp = 30f;     // Góc ngửa lên tối đa
    public float maxRotationDown = -90f;  // Góc chúc xuống tối đa
    public float rotationSpeed = 8f;      // Tốc độ xoay mượt

    [Header("Sounds (kéo file .wav/.ogg vào đây)")]
    public AudioClip flapSound;
    public AudioClip hitSound;

    private Rigidbody2D rb;
    private AudioSource audioSource;
    private bool isDead = false;
    private bool hasStarted = false;   // false = đang ở màn "Get Ready", chưa rơi
    private float originalGravityScale;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();

        // Tắt trọng lực tạm thời để máy bay đứng yên (lơ lửng) lúc chưa bắt đầu chơi
        originalGravityScale = rb.gravityScale;
        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;
    }

    void Update()
    {
        if (isDead) return;

        if (FlapInputPressed())
        {
            if (!hasStarted)
            {
                StartFlying();
            }

            Flap();
        }

        // Chưa bắt đầu thì không xoay, giữ máy bay nằm ngang cho đẹp lúc chờ
        if (hasStarted)
        {
            RotateBird();
        }
    }

    // Được gọi đúng 1 lần, ngay lần tap/click/Space đầu tiên
    void StartFlying()
    {
        hasStarted = true;
        rb.gravityScale = originalGravityScale; // bật trọng lực lại, máy bay bắt đầu rơi/bay bình thường

        if (GameManager.Instance != null)
            GameManager.Instance.StartGame(); // báo cho GameManager ẩn UI Get Ready + bật PipeSpawner
    }

    // Kiểm tra input bằng Input System (mới): đọc trực tiếp trạng thái bàn phím/chuột
    // Mouse.current / Keyboard.current có thể null nếu thiết bị đó không tồn tại (vd: build chỉ chạy trên điện thoại)
    bool FlapInputPressed()
    {
        bool pressed = false;

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            pressed = true;

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            pressed = true;

        return pressed;
    }

    void Flap()
    {
        // Unity 6: Rigidbody2D.velocity đã đổi tên thành linearVelocity
        rb.linearVelocity = Vector2.up * flapForce;

        if (flapSound != null && audioSource != null)
            audioSource.PlayOneShot(flapSound);
    }

    void RotateBird()
    {
        float targetAngle;

        if (rb.linearVelocity.y > 0)
        {
            targetAngle = maxRotationUp;
        }
        else
        {
            // Càng rơi nhanh, chim càng chúc đầu xuống
            targetAngle = Mathf.Clamp(rb.linearVelocity.y * 10f, maxRotationDown, 0f);
        }

        Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    // Va chạm với ống (Pipe) hoặc mặt đất (Ground) đều khiến chim chết
    void OnCollisionEnter2D(Collision2D collision)
    {
        Die();
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        if (hitSound != null && audioSource != null)
            audioSource.PlayOneShot(hitSound);

        if (GameManager.Instance != null)
            GameManager.Instance.GameOver();
    }
}