using UnityEngine;

public class PlayerBullet : MonoBehaviour
{
    [SerializeField] private int damage = 10;
    [SerializeField] private float lifetime = 10f;
    [SerializeField] private float speed = 20f;
    
    private float timer = 0f;
    private Rigidbody2D rb;
    
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.up * speed;
        }
    }
    
    private void Update()
    {
        timer += Time.deltaTime;
        
        // Check if out of bounds
        if (IsOutOfBounds())
        {
            DestroyBullet();
            return;
        }
        
        if (timer > lifetime)
        {
            DestroyBullet();
        }
    }
    
    private bool IsOutOfBounds()
    {
        if (CameraManager.Instance != null)
        {
            return CameraManager.Instance.IsOutOfBounds(transform.position, 1f);
        }
        
        // Fallback
        Vector3 pos = transform.position;
        return pos.x < -10f || pos.x > 10f || pos.y < -10f || pos.y > 10f;
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Boss"))
        {
            Debug.Log($"Player bullet hit boss: {collision.gameObject.name}");
            BossMonster boss = collision.GetComponent<BossMonster>();
            if (boss != null)
            {
                boss.TakeDamage(damage);
                CreateImpactEffect();
                DestroyBullet();
            }
        }
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Boss"))
        {
            Debug.Log($"Player bullet collision with boss: {collision.gameObject.name}");
            BossMonster boss = collision.gameObject.GetComponent<BossMonster>();
            if (boss != null)
            {
                boss.TakeDamage(damage);
                CreateImpactEffect();
                DestroyBullet();
            }
        }
    }
    
    private void CreateImpactEffect()
    {
        // Create a simple visual effect when bullet hits boss
        GameObject impactEffect = new GameObject("BulletImpact");
        impactEffect.transform.position = transform.position;
        
        SpriteRenderer sr = impactEffect.AddComponent<SpriteRenderer>();
        sr.color = new Color(1f, 1f, 0f, 0.8f); // Yellow flash
        
        // Destroy the effect after 0.1 seconds
        Destroy(impactEffect, 0.1f);
    }
    
    private void DestroyBullet()
    {
        Destroy(gameObject);
    }
}
