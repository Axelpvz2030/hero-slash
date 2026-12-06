using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class HeroController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    [Header("Effects")]
    public GameObject puffPrefab;

    private Rigidbody2D rb;
    private int facingDirection = 1; // 1 = Right, -1 = Left
    private bool isAlive = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (!isAlive || Time.timeScale == 0f) return;
        HandleInput();
    }

    void FixedUpdate()
    {
        if (!isAlive) return;
        rb.linearVelocity = new Vector2(facingDirection * moveSpeed, rb.linearVelocity.y);
    }

    private void HandleInput()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            SetDirection(facingDirection * -1);
        }
    }

    private void SetDirection(int dir)
    {
        if (facingDirection == dir) return;
        facingDirection = dir;
        
        // Automatically mirrors the knight sprite and flips the child hitboxes
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * facingDirection;
        transform.localScale = scale;
    }

    public void Die()
    {
        if (!isAlive) return;
        isAlive = false;

        if (puffPrefab != null)
        {
            Instantiate(puffPrefab, transform.position, Quaternion.identity);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.TriggerGameOver();
        }

        Destroy(gameObject);
    }
}