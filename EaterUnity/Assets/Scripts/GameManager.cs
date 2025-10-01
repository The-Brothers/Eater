using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Menu,
        InGame,
        GameOver,
        Exit
    }
    
    [Header("Game References")]
    public PlayerController playerController;
    public CenterObject centerObject;
    public EnemySpawner[] enemySpawners;
    public HealthBar healthBar;
    
    [Header("UI Elements")]
    public Text scoreText;
    public GameObject menuPanel;
    public GameObject gameOverPanel;
    public GameObject gameUI;
    
    [Header("Audio")]
    public AudioSource musicSource;
    public AudioClip gameMusic;
    
    private GameState currentState = GameState.Menu;
    private int score = 0;
    private float enemySpawnTimer = 0f;
    private const float ENEMY_SPAWN_INTERVAL = 350f / 1000f; // Convert from milliseconds
    
    public static GameManager Instance { get; private set; }
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        SetGameState(GameState.Menu);
    }
    
    private void Update()
    {
        switch (currentState)
        {
            case GameState.InGame:
                UpdateGame();
                break;
            case GameState.Menu:
                UpdateMenu();
                break;
            case GameState.GameOver:
                UpdateGameOver();
                break;
        }
    }
    
    private void UpdateGame()
    {
        // Handle input
        HandleInput();
        
        // Spawn enemies automatically
        enemySpawnTimer += Time.deltaTime;
        if (enemySpawnTimer >= ENEMY_SPAWN_INTERVAL)
        {
            enemySpawnTimer -= ENEMY_SPAWN_INTERVAL;
            SpawnRandomEnemy();
        }
        
        // Check game over condition
        if (healthBar.CurrentHealth <= 0)
        {
            SetGameState(GameState.GameOver);
        }
    }
    
    private void UpdateMenu()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            StartGame();
        }
        
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            QuitGame();
        }
    }
    
    private void UpdateGameOver()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            RestartGame();
        }
        
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SetGameState(GameState.Menu);
        }
    }
    
    private void HandleInput()
    {
        // Player movement
        if (Input.GetKeyDown(KeyCode.UpArrow))
            playerController.Move(PlayerController.Direction.Up);
        if (Input.GetKeyDown(KeyCode.DownArrow))
            playerController.Move(PlayerController.Direction.Down);
        if (Input.GetKeyDown(KeyCode.LeftArrow))
            playerController.Move(PlayerController.Direction.Left);
        if (Input.GetKeyDown(KeyCode.RightArrow))
            playerController.Move(PlayerController.Direction.Right);
        
        // Manual enemy spawning
        if (Input.GetKeyDown(KeyCode.Alpha1))
            enemySpawners[0].SpawnEnemy();
        if (Input.GetKeyDown(KeyCode.Alpha2))
            enemySpawners[1].SpawnEnemy();
        if (Input.GetKeyDown(KeyCode.Alpha3))
            enemySpawners[2].SpawnEnemy();
        if (Input.GetKeyDown(KeyCode.Alpha4))
            enemySpawners[3].SpawnEnemy();
        
        // Audio controls
        if (Input.GetKeyDown(KeyCode.M))
            musicSource.mute = true;
        if (Input.GetKeyDown(KeyCode.U))
            musicSource.mute = false;
        
        // Menu
        if (Input.GetKeyDown(KeyCode.Escape))
            SetGameState(GameState.Menu);
    }
    
    private void SpawnRandomEnemy()
    {
        int randomSpawner = Random.Range(0, enemySpawners.Length);
        enemySpawners[randomSpawner].SpawnEnemy();
    }
    
    public void AddScore(int points)
    {
        score += points;
        UpdateScoreDisplay();
    }
    
    private void UpdateScoreDisplay()
    {
        if (scoreText != null)
            scoreText.text = score.ToString();
    }
    
    public void TakeDamage(int damage)
    {
        healthBar.TakeDamage(damage);
    }
    
    public void SetGameState(GameState newState)
    {
        currentState = newState;
        
        switch (currentState)
        {
            case GameState.Menu:
                ShowMenu();
                break;
            case GameState.InGame:
                ShowGame();
                break;
            case GameState.GameOver:
                ShowGameOver();
                break;
            case GameState.Exit:
                QuitGame();
                break;
        }
    }
    
    private void ShowMenu()
    {
        menuPanel.SetActive(true);
        gameUI.SetActive(false);
        gameOverPanel.SetActive(false);
        Time.timeScale = 0f;
        
        if (musicSource.isPlaying)
            musicSource.Stop();
    }
    
    private void ShowGame()
    {
        menuPanel.SetActive(false);
        gameUI.SetActive(true);
        gameOverPanel.SetActive(false);
        Time.timeScale = 1f;
        
        if (!musicSource.isPlaying && gameMusic != null)
        {
            musicSource.clip = gameMusic;
            musicSource.Play();
        }
    }
    
    private void ShowGameOver()
    {
        menuPanel.SetActive(false);
        gameUI.SetActive(false);
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;
        
        if (musicSource.isPlaying)
            musicSource.Stop();
    }
    
    public void StartGame()
    {
        InitializeGame();
        SetGameState(GameState.InGame);
    }
    
    public void RestartGame()
    {
        InitializeGame();
        SetGameState(GameState.InGame);
    }
    
    private void InitializeGame()
    {
        score = 0;
        UpdateScoreDisplay();
        enemySpawnTimer = 0f;
        
        // Reset health bar
        healthBar.ResetHealth();
        
        // Clear all enemies
        foreach (var spawner in enemySpawners)
        {
            spawner.ClearAllEnemies();
        }
        
        // Reset player position
        playerController.ResetPosition();
    }
    
    public void QuitGame()
    {
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}