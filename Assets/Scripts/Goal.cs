using UnityEngine;

public class Goal : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.CompleteLevel();
        }


        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            player.enabled = false;
        }

        Rigidbody rb = other.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
        }
    }
}
