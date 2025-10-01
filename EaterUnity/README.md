# Eater Unity - SDL to Unity Game Conversion

A modern Unity conversion of the classic SDL-based arcade survival game "Eater". Defend your precious steak from waves of carnivorous enemies approaching from all corners of the forest!

## 📖 Description

Eater Unity is a complete conversion of the original SDL/C++ arcade game into Unity using C#. Players control a soldier lost in a dark forest who must defend their last steak from hungry enemies. The goal is to survive as long as possible while racking up points by eliminating enemies before they reach the center.

### Key Features
- **Classic arcade gameplay** with modern Unity enhancements
- **Four-corner enemy spawning system** with intelligent AI
- **Dynamic health system** with visual feedback
- **Retro-style graphics** faithfully converted from original sprites
- **Immersive audio** with background music and sound effects
- **Responsive controls** supporting both keyboard and potential gamepad input
- **Menu system** with game over screens and scoring

## 🔧 Prerequisites/Requirements

### Software Requirements
- **Unity 2021.3 LTS or newer** (recommended: Unity 2022.3 LTS)
- **Operating System**: Windows 10+, macOS 10.15+, or Ubuntu 18.04+
- **Git** (for version control and cloning)

### Hardware Requirements
- **RAM**: Minimum 4GB, Recommended 8GB+
- **Storage**: At least 5GB free space
- **Graphics**: DirectX 11 compatible graphics card
- **Processor**: Intel Core i3 or AMD equivalent

### Unity Packages Required
- **2D Sprite** package
- **Audio** package (included by default)
- **UI Toolkit** or legacy UI system
- **Input System** (optional, for enhanced input handling)

## 🚀 Installation Steps

### 1. Clone the Repository
```bash
# Clone the project
git clone <repository-url>
cd eater-unity

# Or if downloading the ZIP
# Extract the ZIP file to your desired location
```

### 2. Unity Hub Setup
```bash
# Open Unity Hub
# Click "Add" and navigate to the EaterUnity folder
# Select the project folder and click "Add"
```

### 3. Open Project in Unity
1. Launch **Unity Hub**
2. Click **"Open"** or find the project in your projects list
3. Select the **EaterUnity** folder
4. Wait for Unity to import all assets (this may take a few minutes)

### 4. Verify Asset Import
```
EaterUnity/
├── Assets/
│   ├── Sprites/           # Game sprites (player, enemies, etc.)
│   ├── Audio/             # Sound effects and music
│   ├── Scripts/           # C# game logic
│   ├── Scenes/            # Unity scenes
│   └── Prefabs/           # Game object prefabs
```

## ⚙️ Configuration Instructions

### 1. Scene Setup
```csharp
// Open the main game scene
// File > Open Scene > Assets/Scenes/GameScene.unity
```

### 2. GameManager Configuration
1. **Locate GameManager** in the Hierarchy
2. **Configure the following components**:
   ```
   GameManager (Script)
   ├── Player Controller: [Assign Player GameObject]
   ├── Center Object: [Assign Center GameObject]  
   ├── Enemy Spawners: [Assign all 4 EnemySpawner objects]
   ├── Health Bar: [Assign HealthBar UI element]
   ├── Score Text: [Assign UI Text element]
   ├── Menu Panel: [Assign Menu UI Panel]
   ├── Game Over Panel: [Assign GameOver UI Panel]
   └── Game UI: [Assign Game HUD Panel]
   ```

### 3. Audio Configuration
```csharp
// AudioManager settings
public class AudioManagerConfig 
{
    musicVolume: 0.7f        // Background music volume
    sfxVolume: 0.8f          // Sound effects volume  
    backgroundMusic: [Assign get_lucky.ogg]
    hurtSound: [Assign hurt.ogg]
}
```

### 4. Input Configuration
```csharp
// Default key bindings (configurable in PlayerController)
Arrow Keys: Player Movement
1-4 Keys: Manual Enemy Spawning  
M Key: Mute Music
U Key: Unmute Music
ESC Key: Return to Menu
Space: Start/Restart Game
```

### 5. Build Settings
```bash
# For Windows build
File > Build Settings
Platform: PC, Mac & Linux Standalone
Target Platform: Windows
Architecture: x86_64

# For WebGL build  
Platform: WebGL
Compression Format: Brotli
```

## 🎮 Usage Examples

### Basic Gameplay
```csharp
// Starting a new game
1. Run the project in Unity Editor (Ctrl+P) or build executable
2. Click "Start Game" or press Space
3. Use arrow keys to move between the 4 corner positions
4. Enemies will spawn automatically and move toward center
5. Intercept enemies to score points and protect the center
6. Game ends when center health reaches 0
```

### Manual Enemy Spawning (Debug/Testing)
```csharp
// Press number keys during gameplay
Press '1': Spawn enemy from top-left corner
Press '2': Spawn enemy from top-right corner  
Press '3': Spawn enemy from bottom-left corner
Press '4': Spawn enemy from bottom-right corner
```

### Audio Controls
```csharp
// In-game audio management
Press 'M': Mute background music
Press 'U': Unmute background music

// Programmatic audio control
AudioManager.Instance.PlaySFX(soundClip);
AudioManager.Instance.MuteMusic();
AudioManager.Instance.SetMusicVolume(0.5f);
```

### Scripting Examples
```csharp
// Adding new enemy types
public class FastEnemy : Enemy 
{
    void Start() 
    {
        speed = 150f; // Faster than normal enemies
        Initialize(originCorner);
    }
}

// Custom scoring system
public void AddBonusScore(int multiplier) 
{
    int bonusPoints = baseScore * multiplier;
    GameManager.Instance.AddScore(bonusPoints);
}
```

## 🛠️ Troubleshooting

### Common Issues

#### Game Won't Start
```bash
Problem: Black screen or immediate crash
Solution: 
1. Check Unity Console for errors
2. Verify all GameManager references are assigned
3. Ensure Main Camera is present in scene
4. Check that required sprites are imported correctly
```

#### No Audio Playing
```bash
Problem: Music or sound effects not working
Solution:
1. Check AudioManager is present in scene
2. Verify audio files are imported as AudioClips
3. Check system audio levels and Unity mixer settings
4. Ensure AudioSources are not muted
```

#### Enemies Not Spawning
```bash
Problem: No enemies appear during gameplay
Solution:
1. Verify EnemySpawner GameObjects are active
2. Check Enemy prefab is assigned to spawners
3. Ensure Enemy prefab has required components:
   - Enemy script
   - SpriteRenderer  
   - Collider2D (set as Trigger)
```

#### Performance Issues
```bash
Problem: Low FPS or stuttering
Solution:
1. Check for memory leaks in enemy spawning
2. Implement object pooling for enemies
3. Optimize sprite import settings
4. Reduce audio quality if necessary
```

#### Build Errors
```bash
Problem: Compilation errors during build
Solution:
1. Check for missing references in inspector
2. Verify all required packages are installed
3. Clear Library folder and reimport assets
4. Check Unity version compatibility
```

### Debug Commands
```csharp
// Enable debug mode in GameManager
public bool debugMode = true;

// Console commands for testing
Debug.Log($"Current Score: {score}");
Debug.Log($"Active Enemies: {enemyCount}"); 
Debug.Log($"Health Remaining: {healthBar.CurrentHealth}");
```

## 🤝 Contributing Guidelines

### Getting Started
1. **Fork the repository** on GitHub
2. **Create a feature branch**: `git checkout -b feature/amazing-feature`
3. **Follow coding standards** (see below)

### Code Style Standards
```csharp
// Use PascalCase for public members
public class GameManager : MonoBehaviour
{
    // Use camelCase for private fields
    private int currentScore;
    
    // Use meaningful names
    public void AddScore(int points) { }
    
    // Include XML documentation for public methods
    /// <summary>
    /// Spawns an enemy at the specified corner
    /// </summary>
    /// <param name="corner">Corner ID (1-4)</param>
    public void SpawnEnemy(int corner) { }
}
```

### Commit Message Format
```bash
# Format: type(scope): description
feat(gameplay): add power-up system
fix(audio): resolve music loop issue
docs(readme): update installation instructions
style(ui): improve menu button layout
```

### Testing Requirements
```csharp
// Before submitting PR, test:
1. Game starts and runs without errors
2. All input controls work correctly  
3. Audio plays properly
4. UI elements respond appropriately
5. Build process completes successfully
```

### Pull Request Process
1. **Update documentation** for any new features
2. **Add unit tests** where applicable
3. **Ensure build passes** all platforms
4. **Request review** from maintainers

## 📄 License Information

### Project License
```
MIT License

Copyright (c) 2024 Eater Unity Contributors

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

### Third-Party Assets
```
Original Game Assets:
- Original Eater game by Tiago Pereira & Leonn Paiva
- Licensed under original game terms

Unity Engine:
- Unity Technologies
- Licensed under Unity Software License

Audio Assets:
- Background music and sound effects included with original game
- Check individual file licenses for commercial use
```

### Attribution Requirements
When using this project:
1. **Include original license** in distributions
2. **Credit original game creators**: Tiago Pereira & Leonn Paiva
3. **Mention Unity conversion** in credits
4. **Provide source code access** if distributing (MIT License requirement)

---

## 🎯 Quick Start Summary

```bash
# 1. Clone and open in Unity
git clone <repo-url>
# Open EaterUnity folder in Unity Hub

# 2. Verify configuration  
# Check GameManager references in inspector
# Assign UI elements and game objects

# 3. Test run
# Press Play in Unity Editor
# Use arrow keys to move, watch for enemies

# 4. Build and deploy
# File > Build Settings > Build
```

**Happy Gaming! 🎮**

For additional support, please open an issue on GitHub or contact the development team.