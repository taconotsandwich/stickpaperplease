using UnityEngine;

public class JetFighter : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private float acceleration = 40f; // how quickly we reach target speed
    [SerializeField] private float deceleration = 50f; // how quickly we slow down when no input
    [Header("Dash")]
    [SerializeField] private float dashSpeed = 25f;
    [SerializeField] private float dashDuration = 0.18f;
    [SerializeField] private float dashCooldown = 0.5f;
    [SerializeField] private KeyCode dashKey = KeyCode.LeftShift;
    [SerializeField] private float bulletSpeed = 20f;
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 0.1f;
    [SerializeField] private int health = 100;
    
    private float fireTimer = 0f;
    private Rigidbody2D rb;
    private bool isDashing = false;
    private float dashTimer = 0f;
    private float dashCooldownTimer = 0f;
    private Vector2 lastInputDir = Vector2.up;
    private bool isDead = false;

    [Header("Sprites")]
    [SerializeField] private Sprite fireSprite;
    [SerializeField] private Sprite deadSprite;
    private SpriteRenderer spriteRenderer;
    private Sprite defaultSprite;
    
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            defaultSprite = spriteRenderer.sprite;
        }
    }
    
    private void Update()
    {
        if (isDead) return;
        HandleMovement();
        HandleShooting();
        UpdateDashTimers();
    }
    
    private void HandleMovement()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        Vector2 input = new Vector2(horizontal, vertical);
        if (input.sqrMagnitude > 0.0001f)
        {
            lastInputDir = input.normalized;
        }

        // Start dash
        if (Input.GetKeyDown(dashKey) && !isDashing && dashCooldownTimer <= 0f)
        {
            if (lastInputDir.sqrMagnitude < 0.0001f) lastInputDir = Vector2.up;
            isDashing = true;
            dashTimer = dashDuration;
            dashCooldownTimer = dashCooldown + dashDuration;
        }

        if (isDashing)
        {
            rb.linearVelocity = lastInputDir * dashSpeed;
        }
        else
        {
            Vector2 desiredVelocity = input.normalized * speed;
            float rate = input.sqrMagnitude > 0.0001f ? acceleration : deceleration;
            rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, desiredVelocity, rate * Time.deltaTime);
        }
        
        // Clamp position to screen bounds using CameraManager
        Vector3 pos = transform.position;
        if (CameraManager.Instance != null)
        {
            pos = CameraManager.Instance.ClampToScreenBounds(pos);
        }
        else
        {
            // Fallback if CameraManager not available
            pos.x = Mathf.Clamp(pos.x, -8f, 8f);
            pos.y = Mathf.Clamp(pos.y, -5f, 5f);
        }
        transform.position = pos;
    }
    
    private void HandleShooting()
    {
        fireTimer -= Time.deltaTime;
        
        if (fireTimer <= 0f)
        {
            Shoot();
            fireTimer = fireRate;
        }
    }
    
    private void Shoot()
    {
        if (bulletPrefab == null) return;
        
        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position + Vector3.up;
        GameObject bullet = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);
        
        Rigidbody2D bulletRb = bullet.GetComponent<Rigidbody2D>();
        if (bulletRb != null)
        {
            bulletRb.linearVelocity = Vector2.up * bulletSpeed;
        }

        // brief firing sprite flash
        if (fireSprite != null)
        {
            StartCoroutine(FlashSprite(fireSprite, 0.2f));
        }
    }
    
    public void TakeDamage(int damage)
    {
        if (isDead) return;
        health -= damage;
        Debug.Log($"Player health: {health}");
        
        if (health <= 0)
        {
            Die();
        }
    }
    
    private void Die()
    {
        Debug.Log("Player defeated!");
        StartCoroutine(DoDeath());
    }
    
    public int GetHealth() => health;

    private void UpdateDashTimers()
    {
        if (isDashing)
        {
            dashTimer -= Time.deltaTime;
            if (dashTimer <= 0f)
            {
                isDashing = false;
            }
        }
        if (dashCooldownTimer > 0f)
        {
            dashCooldownTimer -= Time.deltaTime;
        }
    }

    private System.Collections.IEnumerator FlashSprite(Sprite s, float duration)
    {
        if (spriteRenderer == null) yield break;
        Sprite prev = spriteRenderer.sprite;
        spriteRenderer.sprite = s;
        yield return new WaitForSecondsRealtime(duration);
        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = defaultSprite != null ? defaultSprite : prev;
        }
    }

    private System.Collections.IEnumerator DoDeath()
    {
        isDead = true;
        // lock movement/physics
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }
        // ensure dead sprite remains visible
        if (spriteRenderer != null && deadSprite != null)
        {
            spriteRenderer.sprite = deadSprite;
        }
        // wait before ending the game (real-time so unaffected by timeScale)
        yield return new WaitForSecondsRealtime(2f);
        // disable input processing by stopping Update via isDead flag
        GameManager.Instance.GameOver(false);
        // do NOT destroy the gameObject so the dead sprite remains on screen
    }
}
