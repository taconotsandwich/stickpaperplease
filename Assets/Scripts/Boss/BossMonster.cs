using UnityEngine;

public class BossMonster : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private GameObject bossProjectilePrefab;
    [SerializeField] private int health = 500;
    [SerializeField] private int damage = 20;
    [SerializeField] private float fireRate = 0.2f;
    [SerializeField] private float projectileSpeed = 10f;
    
    // Movement patterns
    private enum MovementType { Random, HorizontalSine, FigureEight, Circle }
    [Header("Movement")]
    [SerializeField] private MovementType movementType = MovementType.HorizontalSine;
    [SerializeField] private float moveAmplitudeX = 4f;
    [SerializeField] private float moveAmplitudeY = 1.5f;
    [SerializeField] private float moveFrequencyX = 0.5f; // cycles per second
    [SerializeField] private float moveFrequencyY = 0.75f; // cycles per second
    [SerializeField] private float circleRadius = 3f;
    [SerializeField] private float circleAngularSpeed = 0.6f; // radians per second
    [SerializeField] private Vector2 movementCenterOffset = new Vector2(0f, 1f);
    [SerializeField] private float acceleration = 20f; // units/sec^2 for smoothing
    
    // Fire patterns
    private enum FireMode { Down, Aimed, Spread, Circle }
    [Header("Firing")]
    [SerializeField] private FireMode fireMode = FireMode.Aimed;
    [SerializeField] private bool autoCycleFireModes = true;
    [SerializeField] private float fireModeChangeInterval = 6f;
    [SerializeField] private int spreadCount = 5;
    [SerializeField] private float spreadTotalAngle = 35f; // degrees
    [SerializeField] private int circleProjectiles = 12;
    [SerializeField] private float startDelay = 2f; // seconds before boss starts attacking
    
    private float fireTimer = 0f;
    private float fireModeTimer = 0f;
    private float moveTimer = 0f;
    private float movementTime = 0f;
    private Vector2 moveDirection = Vector2.right;
    private Rigidbody2D rb;
    private Transform playerTransform;
    private bool isDead = false;
    private float gameStartTime;
    
    [Header("Sprites")]
    [SerializeField] private Sprite fireSprite;
    [SerializeField] private Sprite deadSprite;
    private SpriteRenderer spriteRenderer;
    private Sprite defaultSprite;
    
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            defaultSprite = spriteRenderer.sprite;
        }
        gameStartTime = Time.time;
    }
    
    private void Update()
    {
        if (isDead) return;
        HandleMovement();
        HandleShooting();
    }
    
    private void HandleMovement()
    {
        movementTime += Time.deltaTime;
        moveTimer += Time.deltaTime;

        Vector3 pos = transform.position;
        Vector2 center = new Vector2(pos.x, pos.y);
        float topBound = 5f, bottomBound = 0f, leftBound = -8f, rightBound = 8f;
        if (CameraManager.Instance != null)
        {
            leftBound = CameraManager.Instance.GetLeftBound();
            rightBound = CameraManager.Instance.GetRightBound();
            bottomBound = CameraManager.Instance.GetBottomBound();
            topBound = CameraManager.Instance.GetTopBound();
            float midY = bottomBound + (topBound - bottomBound) * 0.5f;
            center = new Vector2((leftBound + rightBound) * 0.5f, midY + (topBound - midY) * 0.35f) + movementCenterOffset;
        }

        // Determine desired velocity based on selected pattern
        Vector2 desiredVelocity = rb.linearVelocity;
        switch (movementType)
        {
            case MovementType.Random:
                // Change direction every 3 seconds
                if (moveTimer > 3f)
                {
                    float randomAngle = Random.Range(0f, 360f);
                    moveDirection = new Vector2(Mathf.Cos(randomAngle * Mathf.Deg2Rad), Mathf.Sin(randomAngle * Mathf.Deg2Rad));
                    moveTimer = 0f;
                }
                desiredVelocity = moveDirection.normalized * speed;
                break;

            case MovementType.HorizontalSine:
                // Target a sinusoidal path; steer towards target point using speed limit
                float x = center.x + Mathf.Sin(movementTime * Mathf.PI * 2f * moveFrequencyX) * moveAmplitudeX;
                float y = center.y + Mathf.Sin(movementTime * Mathf.PI * 2f * moveFrequencyY) * moveAmplitudeY;
                Vector2 targetPos = new Vector2(x, y);
                Vector2 toTarget = targetPos - (Vector2)pos;
                desiredVelocity = toTarget.sqrMagnitude > 0.001f ? toTarget.normalized * speed : Vector2.zero;
                break;

            case MovementType.FigureEight:
                float t = movementTime * Mathf.PI * 2f * moveFrequencyX;
                float fx = center.x + moveAmplitudeX * Mathf.Sin(t);
                float fy = center.y + moveAmplitudeY * Mathf.Sin(2f * t + Mathf.PI * 0.5f);
                Vector2 target8 = new Vector2(fx, fy);
                Vector2 to8 = target8 - (Vector2)pos;
                desiredVelocity = to8.sqrMagnitude > 0.001f ? to8.normalized * speed : Vector2.zero;
                break;

            case MovementType.Circle:
                float ang = movementTime * circleAngularSpeed;
                float cx = center.x + circleRadius * Mathf.Cos(ang);
                float cy = center.y + circleRadius * Mathf.Sin(ang);
                Vector2 targetC = new Vector2(cx, cy);
                Vector2 toC = targetC - (Vector2)pos;
                desiredVelocity = toC.sqrMagnitude > 0.001f ? toC.normalized * speed : Vector2.zero;
                break;
        }

        // Smoothly adjust current velocity toward desired velocity with acceleration limits
        Vector2 newVelocity = Vector2.MoveTowards(rb.linearVelocity, desiredVelocity, acceleration * Time.deltaTime);
        rb.linearVelocity = newVelocity;

        // Clamp to upper half of the screen
        Vector3 newPos = transform.position;
        float minY = bottomBound + (topBound - bottomBound) * 0.5f;
        newPos.x = Mathf.Clamp(newPos.x, leftBound + 0.5f, rightBound - 0.5f);
        newPos.y = Mathf.Clamp(newPos.y, minY, topBound - 0.5f);
        transform.position = newPos;
    }
    
    private void HandleShooting()
    {
        // Don't attack until after start delay
        if (Time.time - gameStartTime < startDelay)
        {
            return;
        }

        fireTimer -= Time.deltaTime;
        fireModeTimer += Time.deltaTime;

        if (autoCycleFireModes && fireModeTimer >= fireModeChangeInterval)
        {
            fireModeTimer = 0f;
            // cycle to next mode
            fireMode = (FireMode)(((int)fireMode + 1) % System.Enum.GetValues(typeof(FireMode)).Length);
        }

        if (fireTimer <= 0f)
        {
            TriggerFireFlash();
            switch (fireMode)
            {
                case FireMode.Down:
                    ShootDown();
                    break;
                case FireMode.Aimed:
                    ShootAimed();
                    break;
                case FireMode.Spread:
                    ShootSpread();
                    break;
                case FireMode.Circle:
                    ShootCircle();
                    break;
            }
            fireTimer = fireRate;
        }
    }
    
    private void ShootDown()
    {
        if (bossProjectilePrefab == null) return;
        Vector3 spawnPos = transform.position + Vector3.down * 0.5f;
        GameObject projectile = Instantiate(bossProjectilePrefab, spawnPos, Quaternion.identity);
        Rigidbody2D projRb = projectile.GetComponent<Rigidbody2D>();
        if (projRb != null) projRb.linearVelocity = Vector2.down * projectileSpeed;
    }

    private void ShootAimed()
    {
        if (bossProjectilePrefab == null) return;
        Vector3 spawnPos = transform.position + Vector3.down * 0.5f;
        Vector2 dir = Vector2.down;
        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) playerTransform = player.transform;
        }
        if (playerTransform != null)
        {
            dir = (playerTransform.position - spawnPos).normalized;
        }
        GameObject projectile = Instantiate(bossProjectilePrefab, spawnPos, Quaternion.identity);
        Rigidbody2D projRb = projectile.GetComponent<Rigidbody2D>();
        if (projRb != null) projRb.linearVelocity = dir * projectileSpeed;
    }

    private void ShootSpread()
    {
        if (bossProjectilePrefab == null) return;
        int count = Mathf.Max(2, spreadCount);
        float startAngle = -spreadTotalAngle * 0.5f;
        float step = spreadTotalAngle / (count - 1);

        // Base direction is aimed at player or down if no player
        Vector2 baseDir = Vector2.down;
        if (playerTransform != null)
        {
            baseDir = (playerTransform.position - (transform.position + Vector3.down * 0.5f)).normalized;
        }
        float baseAngle = Mathf.Atan2(baseDir.y, baseDir.x) * Mathf.Rad2Deg;

        for (int i = 0; i < count; i++)
        {
            float ang = baseAngle + startAngle + step * i;
            Vector2 dir = new Vector2(Mathf.Cos(ang * Mathf.Deg2Rad), Mathf.Sin(ang * Mathf.Deg2Rad));
            Vector3 spawnPos = transform.position + Vector3.down * 0.5f;
            GameObject projectile = Instantiate(bossProjectilePrefab, spawnPos, Quaternion.identity);
            Rigidbody2D projRb = projectile.GetComponent<Rigidbody2D>();
            if (projRb != null) projRb.linearVelocity = dir * projectileSpeed;
        }
    }

    private void ShootCircle()
    {
        if (bossProjectilePrefab == null) return;
        int count = Mathf.Max(6, circleProjectiles);
        for (int i = 0; i < count; i++)
        {
            float ang = (360f / count) * i;
            Vector2 dir = new Vector2(Mathf.Cos(ang * Mathf.Deg2Rad), Mathf.Sin(ang * Mathf.Deg2Rad));
            Vector3 spawnPos = transform.position;
            GameObject projectile = Instantiate(bossProjectilePrefab, spawnPos, Quaternion.identity);
            Rigidbody2D projRb = projectile.GetComponent<Rigidbody2D>();
            if (projRb != null) projRb.linearVelocity = dir * projectileSpeed;
        }
    }

    private void TriggerFireFlash()
    {
        if (fireSprite != null)
        {
            StartCoroutine(FlashSprite(fireSprite, 0.2f));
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
    
    
    public void TakeDamage(int damageAmount)
    {
        if (isDead) return;
        health -= damageAmount;
        Debug.Log($"Boss health: {health}");
        
        if (health <= 0)
        {
            Die();
        }
    }
    
    private void Die()
    {
        Debug.Log("Boss defeated!");
        StartCoroutine(DoDeath());
    }

    private System.Collections.IEnumerator DoDeath()
    {
        isDead = true;
        // stop movement/physics
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }
        // persist dead sprite
        if (spriteRenderer != null && deadSprite != null)
        {
            spriteRenderer.sprite = deadSprite;
        }
        // wait before ending the game (real-time)
        yield return new WaitForSecondsRealtime(2f);
        GameManager.Instance.GameOver(true);
        // keep object alive so dead sprite stays visible
    }
    
    public int GetHealth() => health;
    public int GetDamage() => damage;
}
