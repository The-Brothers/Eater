using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawner Settings")]
    public int spawnerId = 1; // 1-4 corresponding to the 4 corners
    public GameObject enemyPrefab;
    
    [Header("Stream Animation")]
    public SpriteRenderer streamRenderer;
    public Sprite[] streamAnimationFrames;
    public float animationSpeed = 0.2f;
    
    private List<Enemy> activeEnemies = new List<Enemy>();
    private float animationTimer = 0f;
    private int currentFrame = 0;
    
    [Header("Position Settings")]
    public Vector3[] spawnerPositions = new Vector3[4]
    {
        new Vector3(-4.5f, 4.5f, 0f),   // Corner 1: Top-left
        new Vector3(4.5f, 4.5f, 0f),    // Corner 2: Top-right
        new Vector3(-4.5f, -4.5f, 0f),  // Corner 3: Bottom-left
        new Vector3(4.5f, -4.5f, 0f)    // Corner 4: Bottom-right
    };
    
    private void Start()
    {
        // Set spawner position based on ID
        if (spawnerId >= 1 && spawnerId <= 4)
        {
            transform.position = spawnerPositions[spawnerId - 1];
        }
        
        // Initialize stream renderer
        if (streamRenderer == null)
        {
            streamRenderer = GetComponent<SpriteRenderer>();
        }
    }
    
    private void Update()
    {
        // Update stream animation
        UpdateStreamAnimation();
        
        // Clean up destroyed enemies from list
        activeEnemies.RemoveAll(enemy => enemy == null);
    }
    
    private void UpdateStreamAnimation()
    {
        if (streamAnimationFrames != null && streamAnimationFrames.Length > 0 && streamRenderer != null)
        {
            animationTimer += Time.deltaTime;
            
            if (animationTimer >= animationSpeed)
            {
                animationTimer -= animationSpeed;
                currentFrame = (currentFrame + 1) % streamAnimationFrames.Length;
                streamRenderer.sprite = streamAnimationFrames[currentFrame];
            }
        }
    }
    
    public void SpawnEnemy()
    {
        if (enemyPrefab == null)
        {
            Debug.LogWarning($"Enemy prefab not assigned to spawner {spawnerId}");
            return;
        }
        
        // Create enemy at spawner position
        GameObject enemyObject = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
        Enemy enemy = enemyObject.GetComponent<Enemy>();
        
        if (enemy != null)
        {
            // Initialize enemy with this spawner's ID
            enemy.Initialize(spawnerId);
            
            // Add to active enemies list
            activeEnemies.Add(enemy);
            
            // Ensure enemy has proper tag
            if (!enemyObject.CompareTag("Enemy"))
            {
                enemyObject.tag = "Enemy";
            }
        }
        else
        {
            Debug.LogError("Enemy prefab missing Enemy component!");
            Destroy(enemyObject);
        }
    }
    
    public void RemoveEnemy(Enemy enemy)
    {
        if (activeEnemies.Contains(enemy))
        {
            activeEnemies.Remove(enemy);
        }
    }
    
    public void ClearAllEnemies()
    {
        // Destroy all active enemies
        foreach (Enemy enemy in activeEnemies)
        {
            if (enemy != null)
            {
                Destroy(enemy.gameObject);
            }
        }
        
        activeEnemies.Clear();
    }
    
    public List<Enemy> GetActiveEnemies()
    {
        // Clean up null references and return current list
        activeEnemies.RemoveAll(enemy => enemy == null);
        return new List<Enemy>(activeEnemies);
    }
    
    public int GetActiveEnemyCount()
    {
        activeEnemies.RemoveAll(enemy => enemy == null);
        return activeEnemies.Count;
    }
    
    // For debugging - show spawner info
    private void OnDrawGizmos()
    {
        // Draw spawner position
        Gizmos.color = Color.yellow;
        
        Vector3 pos = (spawnerId >= 1 && spawnerId <= 4) ? 
            spawnerPositions[spawnerId - 1] : transform.position;
            
        Gizmos.DrawWireCube(pos, Vector3.one * 0.5f);
        
        // Draw connection to center
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(pos, Vector3.zero);
    }
    
    private void OnDrawGizmosSelected()
    {
        // Draw all spawner positions when selected
        Gizmos.color = Color.green;
        for (int i = 0; i < spawnerPositions.Length; i++)
        {
            Vector3 pos = spawnerPositions[i];
            Gizmos.DrawWireCube(pos, Vector3.one * 0.3f);
            
            // Label the corners
            #if UNITY_EDITOR
            UnityEditor.Handles.Label(pos + Vector3.up * 0.5f, $"Corner {i + 1}");
            #endif
        }
    }
}