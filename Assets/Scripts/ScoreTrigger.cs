using UnityEngine;

// Gắn vào GameObject con "ScoreZone" (BoxCollider2D, tick sẵn Is Trigger)
// nằm ở giữa khe hở giữa ống trên và ống dưới
public class ScoreTrigger : MonoBehaviour
{
    private bool scored = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (scored) return;

        // Chim (GameObject Bird) phải được gắn Tag = "Player"
        if (other.CompareTag("Player"))
        {
            scored = true;
            if (GameManager.Instance != null)
                GameManager.Instance.AddScore();
        }
    }
}