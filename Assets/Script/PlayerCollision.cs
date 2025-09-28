using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private Vector3 startPos;   // vị trí spawn ban đầu

    void Start()
    {
        // Lưu vị trí ban đầu của player để respawn
        startPos = transform.position;
    }

    // Nếu Hazards để Collider là Trigger
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Hazard"))
        {
            Debug.Log("Player chết vào Hazard!");
            Respawn();
        }
    }

    // Nếu Hazards để Collider không phải Trigger thì dùng cái này
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Hazard"))
        {
            Debug.Log("Player chết vào Hazard!");
            Respawn();
        }
    }

    // Hàm respawn
    void Respawn()
    {
        // Reset vị trí player về chỗ spawn
        transform.position = startPos;

        // Reset vận tốc Rigidbody để tránh bị "bay" lung tung
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }
}
