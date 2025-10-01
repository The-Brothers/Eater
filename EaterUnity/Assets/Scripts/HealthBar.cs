using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [Header("Health Bar Settings")]
    public int maxHealth = 10;
    public int currentHealth;
    
    [Header("UI Components")]
    public Slider healthSlider;
    public Image fillImage;
    public Text healthText;
    
    [Header("Visual Settings")]
    public Gradient healthGradient;
    public Color fullHealthColor = Color.green;
    public Color lowHealthColor = Color.red;
    
    [Header("Animation")]
    public bool animateChanges = true;
    public float animationSpeed = 2f;
    
    private float targetHealthPercent;
    private float currentDisplayPercent;
    
    public int CurrentHealth => currentHealth;
    
    private void Start()
    {
        // Initialize health
        currentHealth = maxHealth;
        targetHealthPercent = 1f;
        currentDisplayPercent = 1f;
        
        // Get components if not assigned
        if (healthSlider == null)
            healthSlider = GetComponent<Slider>();
        
        if (fillImage == null && healthSlider != null)
            fillImage = healthSlider.fillRect.GetComponent<Image>();
        
        // Setup slider
        if (healthSlider != null)
        {
            healthSlider.maxValue = 1f;
            healthSlider.value = 1f;
        }
        
        UpdateHealthDisplay();
    }
    
    private void Update()
    {
        // Animate health bar changes
        if (animateChanges && currentDisplayPercent != targetHealthPercent)
        {
            currentDisplayPercent = Mathf.MoveTowards(currentDisplayPercent, 
                targetHealthPercent, animationSpeed * Time.deltaTime);
                
            UpdateSliderDisplay();
        }
    }
    
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        
        // Clamp health to valid range
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        
        // Update target percentage
        targetHealthPercent = maxHealth > 0 ? (float)currentHealth / maxHealth : 0f;
        
        if (!animateChanges)
        {
            currentDisplayPercent = targetHealthPercent;
        }
        
        UpdateHealthDisplay();
    }
    
    public void Heal(int healAmount)
    {
        currentHealth += healAmount;
        
        // Clamp health to valid range
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        
        // Update target percentage
        targetHealthPercent = maxHealth > 0 ? (float)currentHealth / maxHealth : 0f;
        
        if (!animateChanges)
        {
            currentDisplayPercent = targetHealthPercent;
        }
        
        UpdateHealthDisplay();
    }
    
    public void SetHealth(int newHealth)
    {
        currentHealth = Mathf.Clamp(newHealth, 0, maxHealth);
        targetHealthPercent = maxHealth > 0 ? (float)currentHealth / maxHealth : 0f;
        
        if (!animateChanges)
        {
            currentDisplayPercent = targetHealthPercent;
        }
        
        UpdateHealthDisplay();
    }
    
    public void ResetHealth()
    {
        currentHealth = maxHealth;
        targetHealthPercent = 1f;
        currentDisplayPercent = 1f;
        UpdateHealthDisplay();
    }
    
    private void UpdateHealthDisplay()
    {
        UpdateSliderDisplay();
        UpdateHealthText();
    }
    
    private void UpdateSliderDisplay()
    {
        if (healthSlider != null)
        {
            healthSlider.value = currentDisplayPercent;
        }
        
        // Update fill color
        if (fillImage != null)
        {
            if (healthGradient != null && healthGradient.colorKeys.Length > 0)
            {
                fillImage.color = healthGradient.Evaluate(currentDisplayPercent);
            }
            else
            {
                // Fallback to simple color lerp
                fillImage.color = Color.Lerp(lowHealthColor, fullHealthColor, currentDisplayPercent);
            }
        }
    }
    
    private void UpdateHealthText()
    {
        if (healthText != null)
        {
            healthText.text = $"{currentHealth}/{maxHealth}";
        }
    }
    
    public float GetHealthPercentage()
    {
        return targetHealthPercent;
    }
    
    public bool IsEmpty()
    {
        return currentHealth <= 0;
    }
    
    public bool IsFull()
    {
        return currentHealth >= maxHealth;
    }
    
    public void RemoveHp(int amount)
    {
        // Legacy method name from original SDL code
        TakeDamage(amount);
    }
    
    // For debugging
    [System.Diagnostics.Conditional("UNITY_EDITOR")]
    private void OnValidate()
    {
        if (Application.isPlaying)
        {
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
            targetHealthPercent = maxHealth > 0 ? (float)currentHealth / maxHealth : 0f;
            UpdateHealthDisplay();
        }
    }
}