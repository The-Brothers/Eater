using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public enum Direction
    {
        Up,
        Down,
        Left,
        Right
    }
    
    [Header("Player Settings")]
    public float movementSpeed = 5f;
    
    [Header("Position Configuration")]
    public Vector2[] positions = new Vector2[4]
    {
        new Vector2(-1f, -1f),  // Position 0: Bottom-left
        new Vector2(1f, -1f),   // Position 1: Bottom-right  
        new Vector2(1f, 1f),    // Position 2: Top-right
        new Vector2(-1f, 1f)    // Position 3: Top-left
    };
    
    private int currentPosition = 0;
    private bool isMoving = false;
    private Vector3 targetWorldPosition;
    
    [Header("Components")]
    private SpriteRenderer spriteRenderer;
    private Collider2D playerCollider;
    
    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerCollider = GetComponent<Collider2D>();
        
        // Set initial position
        ResetPosition();
    }
    
    private void Update()
    {
        if (isMoving)
        {
            // Smoothly move to target position
            transform.position = Vector3.MoveTowards(transform.position, targetWorldPosition, 
                movementSpeed * Time.deltaTime);
            
            // Check if we've reached the target
            if (Vector3.Distance(transform.position, targetWorldPosition) < 0.01f)
            {
                transform.position = targetWorldPosition;
                isMoving = false;
            }
        }
    }
    
    public void Move(Direction direction)
    {
        if (isMoving) return; // Don't allow movement while already moving
        
        int newPosition = currentPosition;
        
        switch (direction)
        {
            case Direction.Up:
                if (currentPosition == 0) newPosition = 3;      // Bottom-left to Top-left
                else if (currentPosition == 1) newPosition = 2; // Bottom-right to Top-right
                break;
                
            case Direction.Down:
                if (currentPosition == 3) newPosition = 0;      // Top-left to Bottom-left
                else if (currentPosition == 2) newPosition = 1; // Top-right to Bottom-right
                break;
                
            case Direction.Right:
                if (currentPosition == 0) newPosition = 1;      // Bottom-left to Bottom-right
                else if (currentPosition == 3) newPosition = 2; // Top-left to Top-right
                break;
                
            case Direction.Left:
                if (currentPosition == 2) newPosition = 3;      // Top-right to Top-left
                else if (currentPosition == 1) newPosition = 0; // Bottom-right to Bottom-left
                break;
        }
        
        // Only move if the position actually changed
        if (newPosition != currentPosition)
        {
            currentPosition = newPosition;
            MoveToPosition(currentPosition);
        }
    }
    
    private void MoveToPosition(int positionIndex)
    {
        if (positionIndex < 0 || positionIndex >= positions.Length) return;
        
        // Convert local position to world position relative to center (0,0)
        Vector2 localPos = positions[positionIndex];
        targetWorldPosition = new Vector3(localPos.x * 2.5f, localPos.y * 2.5f, 0f);
        
        isMoving = true;
    }
    
    public void ResetPosition()
    {
        currentPosition = 0;
        Vector2 localPos = positions[currentPosition];
        Vector3 worldPos = new Vector3(localPos.x * 2.5f, localPos.y * 2.5f, 0f);
        transform.position = worldPos;
        targetWorldPosition = worldPos;
        isMoving = false;
    }
    
    public Vector3 GetCurrentPosition()
    {
        return transform.position;
    }
    
    public int GetCurrentPositionIndex()
    {
        return currentPosition;
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            // Player collided with enemy - destroy enemy and add score
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null)
            {
                GameManager.Instance.AddScore(1);
                enemy.DestroyEnemy();
            }
        }
    }
    
    // For debugging - draw gizmos to show player positions
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.blue;
        for (int i = 0; i < positions.Length; i++)
        {
            Vector2 localPos = positions[i];
            Vector3 worldPos = new Vector3(localPos.x * 2.5f, localPos.y * 2.5f, 0f);
            Gizmos.DrawWireSphere(worldPos, 0.3f);
        }
        
        // Draw current target
        if (Application.isPlaying)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(targetWorldPosition, 0.2f);
        }
    }
}