using UnityEngine;

// Gắn vào GameObject cha "PipePair" (chứa ống trên + ống dưới + vùng tính điểm)
public class PipeMover : MonoBehaviour
{
    public float moveSpeed = 3f;   // Tốc độ trôi sang trái
    public float destroyX = -12f;  // Toạ độ X khi ra khỏi màn hình thì tự huỷ

    void Update()
    {
        transform.position += Vector3.left * moveSpeed * Time.deltaTime;

        if (transform.position.x < destroyX)
        {
            Destroy(gameObject);
        }
    }
}