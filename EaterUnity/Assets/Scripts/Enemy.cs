using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Enemy Settings")]
    public float speed = 100f; // pixels per second, matching original
    public int originCorner = 1; // 1-4 representing which corner spawned from
    
    private Vector3 velocity;
    private Vector3 startPosition;
    private SpriteRenderer spriteRenderer;
    private Collider2D enemyCollider;
    private bool isFlipped = false;
    
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        enemyCollider = GetComponent<Collider2D>();
    }
    
    public void Initialize(int corner)
    {
        originCorner = corner;
        SetupMovement();
    }
    
    private void SetupMovement()
    {
        // Convert Unity units to match original SDL coordinates
        // Original game had screen size around 400x400 pixels
        // Unity world units are scaled differently, so we adjust
        float scaleFactor = 0.01f; // Convert from pixels per second to Unity units
        float actualSpeed = speed * scaleFactor;
        
        switch (originCorner)
        {
            case 1: // Top-left corner (stream1 in original)
                startPosition = new Vector3(-5f, 5f, 0f);
                velocity = new Vector3(actualSpeed, -actualSpeed, 0f);
                break;
                
            case 2: // Top-right corner (stream2 in original) 
                startPosition = new Vector3(5f, 5f, 0f);
                velocity = new Vector3(-actualSpeed, -actualSpeed, 0f);
                FlipSprite(); // Flip horizontally like original
                break;
                
            case 3: // Bottom-left corner (stream3 in original)
                startPosition = new Vector3(-5f, -5f, 0f);
                velocity = new Vector3(actualSpeed, actualSpeed, 0f);
                break;
                
            case 4: // Bottom-right corner (stream4 in original)
                startPosition = new Vector3(5f, -5f, 0f);
                velocity = new Vector3(-actualSpeed, actualSpeed, 0f);
                FlipSprite(); // Flip horizontally like original
                break;
        }
        
        transform.position = startPosition;
    }
    
    private void FlipSprite()
    {
        if (!isFlipped && spriteRenderer != null)
        {
            spriteRenderer.flipX = true;
            isFlipped = true;
        }
    }
    
    private void Update()
    {
        // Move toward center
        transform.position += velocity * Time.deltaTime;
        
        // Optional: Remove enemy if it gets too far from center (cleanup)
        if (Vector3.Distance(transform.position, Vector3.zero) > 10f)
        {
            DestroyEnemy();
        }
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Center"))
        {
            // Enemy reached the center - damage it and destroy this enemy
            GameManager.Instance.TakeDamage(1);
            
            // Play hurt sound through center object
            CenterObject center = other.GetComponent<CenterObject>();
            if (center != null)
            {
                center.PlayHurtSound();
            }
            
            DestroyEnemy();
        }
        else if (other.CompareTag("Player"))
        {
            // This collision is handled by PlayerController
            // Enemy will be destroyed by the player script
        }
    }
    
    public void DestroyEnemy()
    {
        // Remove from spawner's list if needed
        EnemySpawner spawner = FindObjectOfType<EnemySpawner>();
        if (spawner != null)
        {
            spawner.RemoveEnemy(this);
        }
        
        // Destroy the game object
        Destroy(gameObject);
    }
    
    public Vector3 GetVelocity()
    {
        return velocity;
    }
    
    public int GetOriginCorner()
    {
        return originCorner;
    }
    
    // For debugging - draw gizmos to show movement direction
    private void OnDrawGizmos()
    {
        if (Application.isPlaying)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawRay(transform.position, velocity.normalized * 0.5f);
        }
    }
}