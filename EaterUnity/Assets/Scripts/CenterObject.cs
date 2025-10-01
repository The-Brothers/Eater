using UnityEngine;

public class CenterObject : MonoBehaviour
{
    [Header("Center Settings")]
    public int maxHealth = 10;
    
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip hurtSound;
    public float hurtSoundVolume = 0.3f;
    
    [Header("Visual Effects")]
    public SpriteRenderer spriteRenderer;
    public Color normalColor = Color.white;
    public Color hurtColor = Color.red;
    public float hurtFlashDuration = 0.2f;
    
    private int currentHealth;
    private bool isFlashing = false;
    private float flashTimer = 0f;
    
    private void Start()
    {
        currentHealth = maxHealth;
        
        // Get components if not assigned
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
            
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
        
        // Set initial color
        if (spriteRenderer != null)
            spriteRenderer.color = normalColor;
        
        // Configure audio source for hurt sound
        if (audioSource != null)
        {
            audioSource.volume = hurtSoundVolume;
            audioSource.playOnAwake = false;
        }
        
        // Ensure center has proper tag
        if (!gameObject.CompareTag("Center"))
        {
            gameObject.tag = "Center";
        }
    }
    
    private void Update()
    {
        // Handle hurt flash effect
        if (isFlashing)
        {
            flashTimer += Time.deltaTime;
            
            // Alternate between hurt and normal color
            float flashProgress = flashTimer / hurtFlashDuration;
            bool showHurt = Mathf.Sin(flashProgress * Mathf.PI * 8f) > 0f; // Fast flashing
            
            if (spriteRenderer != null)
            {
                spriteRenderer.color = showHurt ? hurtColor : normalColor;
            }
            
            // End flashing after duration
            if (flashTimer >= hurtFlashDuration)
            {
                isFlashing = false;
                flashTimer = 0f;
                
                if (spriteRenderer != null)
                    spriteRenderer.color = normalColor;
            }
        }
    }
    
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        
        // Ensure health doesn't go below 0
        if (currentHealth < 0)
            currentHealth = 0;
        
        // Start hurt flash
        StartHurtFlash();
        
        // Play hurt sound
        PlayHurtSound();
        
        // Check for game over
        if (currentHealth <= 0)
        {
            // Center is destroyed - game over
            GameManager.Instance.SetGameState(GameManager.GameState.GameOver);
        }
    }
    
    public void PlayHurtSound()
    {
        if (audioSource != null && hurtSound != null)
        {
            audioSource.PlayOneShot(hurtSound);
        }
    }
    
    private void StartHurtFlash()
    {
        isFlashing = true;
        flashTimer = 0f;
    }
    
    public void ResetHealth()
    {
        currentHealth = maxHealth;
        
        // Stop any flashing
        isFlashing = false;
        flashTimer = 0f;
        
        if (spriteRenderer != null)
            spriteRenderer.color = normalColor;
    }
    
    public int GetCurrentHealth()
    {
        return currentHealth;
    }
    
    public int GetMaxHealth()
    {
        return maxHealth;
    }
    
    public float GetHealthPercentage()
    {
        return maxHealth > 0 ? (float)currentHealth / maxHealth : 0f;
    }
    
    // Handle collision detection
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            // Enemy collision is handled by the Enemy script itself
            // This is here as a backup/debugging aid
        }
    }
    
    // For debugging - draw center area
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, Vector3.one * 0.8f);
        
        // Draw health indicator
        if (Application.isPlaying)
        {
            float healthPercent = GetHealthPercentage();
            Gizmos.color = Color.Lerp(Color.red, Color.green, healthPercent);
            Gizmos.DrawCube(transform.position + Vector3.up * 1.2f, 
                new Vector3(healthPercent * 2f, 0.2f, 0f));
        }
    }
    
    private void OnDrawGizmosSelected()
    {
        // Draw protection radius
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, 1f);
    }
}