using UnityEngine;
using UnityEngine.UI;

public class MenuUI : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject mainMenuPanel;
    public GameObject gameOverPanel;
    
    [Header("Main Menu Elements")]
    public Button startButton;
    public Button exitButton;
    public Text titleText;
    
    [Header("Game Over Elements")]
    public Button restartButton;
    public Button menuButton;
    public Text gameOverText;
    public Text finalScoreText;
    
    [Header("Instructions")]
    public Text instructionsText;
    
    private void Start()
    {
        SetupUI();
        SetupButtons();
    }
    
    private void SetupUI()
    {
        // Set up title text
        if (titleText != null)
        {
            titleText.text = "EATER";
        }
        
        // Set up game over text
        if (gameOverText != null)
        {
            gameOverText.text = "GAME OVER";
        }
        
        // Set up instructions
        if (instructionsText != null)
        {
            instructionsText.text = "Arrow Keys: Move Player\n" +
                                   "1-4: Manual Enemy Spawn\n" +
                                   "M: Mute Music\n" +
                                   "U: Unmute Music\n" +
                                   "ESC: Menu\n" +
                                   "SPACE: Start/Restart";
        }
    }
    
    private void SetupButtons()
    {
        // Main menu buttons
        if (startButton != null)
        {
            startButton.onClick.AddListener(StartGame);
        }
        
        if (exitButton != null)
        {
            exitButton.onClick.AddListener(ExitGame);
        }
        
        // Game over buttons
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(RestartGame);
        }
        
        if (menuButton != null)
        {
            menuButton.onClick.AddListener(ReturnToMenu);
        }
    }
    
    public void ShowMainMenu()
    {
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(true);
            
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }
    
    public void ShowGameOverMenu(int finalScore)
    {
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);
            
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
            
        // Update final score display
        if (finalScoreText != null)
        {
            finalScoreText.text = $"Final Score: {finalScore}";
        }
    }
    
    public void HideAllMenus()
    {
        if (mainMenuPanel != null)
            mainMenuPanel.SetActive(false);
            
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }
    
    private void StartGame()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartGame();
        }
    }
    
    private void RestartGame()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestartGame();
        }
    }
    
    private void ReturnToMenu()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetGameState(GameManager.GameState.Menu);
        }
    }
    
    private void ExitGame()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.QuitGame();
        }
    }
}