using UnityEngine;

public class BossProjectile : MonoBehaviour
{
    [SerializeField] private float lifetime = 10f;
    [SerializeField] private float rotationSpeed = 360f;
    
    private BossMonster boss;
    private float timer = 0f;
    private Rigidbody2D rb;
    private bool hasHit = false;
    
    private void Start()
    {
        boss = FindObjectOfType<BossMonster>();
        rb = GetComponent<Rigidbody2D>();
    }
    
    private void Update()
    {
        timer += Time.deltaTime;
        
        // Check if out of bounds
        if (IsOutOfBounds())
        {
            DestroyProjectile();
            return;
        }
        
        // Rotate the projectile
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
        
        if (timer > lifetime)
        {
            DestroyProjectile();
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
        if (!hasHit && collision.CompareTag("Player"))
        {
            hasHit = true;
            Debug.Log($"Boss projectile hit player: {collision.gameObject.name}");
            JetFighter player = collision.GetComponent<JetFighter>();
            if (player != null && boss != null)
            {
                player.TakeDamage(boss.GetDamage());
                CreateImpactEffect();
            }
            DestroyProjectile();
        }
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!hasHit && collision.gameObject.CompareTag("Player"))
        {
            hasHit = true;
            Debug.Log($"Boss projectile collision with player: {collision.gameObject.name}");
            JetFighter player = collision.gameObject.GetComponent<JetFighter>();
            if (player != null && boss != null)
            {
                player.TakeDamage(boss.GetDamage());
                CreateImpactEffect();
            }
            DestroyProjectile();
        }
    }
    
    private void CreateImpactEffect()
    {
        // Create a simple visual effect when projectile hits player
        GameObject impactEffect = new GameObject("ProjectileImpact");
        impactEffect.transform.position = transform.position;
        
        SpriteRenderer sr = impactEffect.AddComponent<SpriteRenderer>();
        sr.color = new Color(1f, 0f, 0f, 0.8f); // Red flash
        
        // Destroy the effect after 0.1 seconds
        Destroy(impactEffect, 0.1f);
    }
    
    private void DestroyProjectile()
    {
        Destroy(gameObject);
    }
}
