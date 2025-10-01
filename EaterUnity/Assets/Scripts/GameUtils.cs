using UnityEngine;

namespace EaterGame
{
    /// <summary>
    /// Utility class containing helper functions and constants used throughout the Eater game
    /// </summary>
    public static class GameConstants
    {
        // Game dimensions matching original SDL version
        public const int SCREEN_WIDTH = 400;
        public const int SCREEN_HEIGHT = 400;
        public const int FPS = 60;
        
        // Player positions (matching original game logic)
        public const int PLAYER_POSITION_COUNT = 4;
        public const float PLAYER_MOVEMENT_SCALE = 2.5f;
        
        // Enemy settings
        public const float ENEMY_BASE_SPEED = 100f; // pixels per second
        public const float ENEMY_SPAWN_INTERVAL = 0.35f; // seconds
        
        // Health settings
        public const int MAX_HEALTH = 10;
        public const int ENEMY_DAMAGE = 1;
        
        // Score settings
        public const int ENEMY_KILL_SCORE = 1;
        
        // Audio settings
        public const float DEFAULT_MUSIC_VOLUME = 0.7f;
        public const float DEFAULT_SFX_VOLUME = 0.8f;
        
        // Tags
        public const string TAG_PLAYER = "Player";
        public const string TAG_ENEMY = "Enemy";
        public const string TAG_CENTER = "Center";
        public const string TAG_SPAWNER = "Spawner";
    }
    
    /// <summary>
    /// Game states matching the original SDL implementation
    /// </summary>
    public enum GameStateType
    {
        MENU = 0,
        INGAME = 1,
        GAMEOVER = 2,
        EXIT = 3
    }
    
    /// <summary>
    /// Audio types for sound management
    /// </summary>
    public enum AudioType
    {
        MUSIC,
        SFX
    }
    
    /// <summary>
    /// Utility functions for game mechanics
    /// </summary>
    public static class GameUtils
    {
        /// <summary>
        /// Load and configure a sprite for use in the game
        /// </summary>
        /// <param name="spritePath">Path to the sprite in Resources folder</param>
        /// <returns>Configured sprite</returns>
        public static Sprite LoadSprite(string spritePath)
        {
            Sprite sprite = Resources.Load<Sprite>(spritePath);
            if (sprite == null)
            {
                Debug.LogError($"Failed to load sprite at path: {spritePath}");
            }
            return sprite;
        }
        
        /// <summary>
        /// Load and configure an audio clip for use in the game
        /// </summary>
        /// <param name="audioPath">Path to the audio file in Resources folder</param>
        /// <returns>Configured audio clip</returns>
        public static AudioClip LoadAudioClip(string audioPath)
        {
            AudioClip clip = Resources.Load<AudioClip>(audioPath);
            if (clip == null)
            {
                Debug.LogError($"Failed to load audio clip at path: {audioPath}");
            }
            return clip;
        }
        
        /// <summary>
        /// Check collision between two rectangles (matching SDL collision detection)
        /// </summary>
        /// <param name="rect1">First rectangle bounds</param>
        /// <param name="rect2">Second rectangle bounds</param>
        /// <returns>True if rectangles overlap</returns>
        public static bool CheckCollision(Bounds rect1, Bounds rect2)
        {
            return rect1.Intersects(rect2);
        }
        
        /// <summary>
        /// Convert screen pixel coordinates to Unity world coordinates
        /// </summary>
        /// <param name="pixelX">X coordinate in pixels</param>
        /// <param name="pixelY">Y coordinate in pixels</param>
        /// <returns>World position</returns>
        public static Vector3 PixelToWorldPosition(float pixelX, float pixelY)
        {
            // Convert from SDL pixel coordinates (0,0 at top-left) to Unity world coordinates (0,0 at center)
            float worldX = (pixelX - SCREEN_WIDTH / 2f) * 0.01f;
            float worldY = (SCREEN_HEIGHT / 2f - pixelY) * 0.01f;
            return new Vector3(worldX, worldY, 0f);
        }
        
        /// <summary>
        /// Get a random spawn corner (1-4)
        /// </summary>
        /// <returns>Random corner number</returns>
        public static int GetRandomSpawnCorner()
        {
            return Random.Range(1, 5); // 1, 2, 3, or 4
        }
        
        /// <summary>
        /// Calculate movement vector from corner to center
        /// </summary>
        /// <param name="corner">Corner number (1-4)</param>
        /// <param name="speed">Movement speed</param>
        /// <returns>Movement vector</returns>
        public static Vector3 GetMovementVector(int corner, float speed)
        {
            float scaledSpeed = speed * 0.01f; // Convert pixels/sec to Unity units/sec
            
            switch (corner)
            {
                case 1: // Top-left
                    return new Vector3(scaledSpeed, -scaledSpeed, 0f);
                case 2: // Top-right
                    return new Vector3(-scaledSpeed, -scaledSpeed, 0f);
                case 3: // Bottom-left
                    return new Vector3(scaledSpeed, scaledSpeed, 0f);
                case 4: // Bottom-right
                    return new Vector3(-scaledSpeed, scaledSpeed, 0f);
                default:
                    Debug.LogError($"Invalid corner number: {corner}");
                    return Vector3.zero;
            }
        }
        
        /// <summary>
        /// Format score for display (matching original game formatting)
        /// </summary>
        /// <param name="score">Raw score value</param>
        /// <returns>Formatted score string</returns>
        public static string FormatScore(int score)
        {
            return score.ToString();
        }
        
        /// <summary>
        /// Clamp value to valid health range
        /// </summary>
        /// <param name="health">Health value to clamp</param>
        /// <returns>Clamped health value</returns>
        public static int ClampHealth(int health)
        {
            return Mathf.Clamp(health, 0, MAX_HEALTH);
        }
    }
}