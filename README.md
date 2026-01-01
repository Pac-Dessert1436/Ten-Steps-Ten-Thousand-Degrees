# Ten Steps, Ten Thousand Degrees (VB.NET and Python Implementations)

![](screenshot.png)

## Description
_Ten Steps, Ten Thousand Degrees_ (Chinese: 十步万度 Shíbù Wàndù) is a strategic puzzle game played on a 5x5 grid. Each cell contains a disk with a pointer that can rotate in four directions (up, right, down, left). The objective is to create chain reactions by clicking on disks, strategically planning your moves to maximize your score within 10 moves.

## Game Mechanics

### Core Gameplay
- **Grid Layout**: 5x5 grid of interactive disks
- **Disks**: Each disk has a pointer that can point in one of four directions (0°, 90°, 180°, 270°)
- **Chain Reactions**: When a disk is clicked:
  1. It rotates 90° clockwise
  2. After rotation, it points to an adjacent disk
  3. The pointed disk will then rotate 90° clockwise, continuing the chain
  4. This continues until a disk points out of bounds

### Scoring System
- Each disk rotation earns **90 points**
- Longer chain reactions yield exponentially higher scores
- Strategy lies in creating the longest possible chains with each move

### Game End Conditions
- The game ends after **10 moves** are completed
- No moves can be made during an active chain reaction

## Controls

### Mouse Controls
- **Left Click**: Click on any disk to start a chain reaction (uses 1 move)

### Keyboard Controls
- **R**: Reset the game at any time
- **Escape** (VB.NET only): Exit the game
- **Close Window** (Python only): Exit the game

## Implementation

This game is implemented in two programming languages with identical gameplay but different underlying frameworks:

### VB.NET Version
- **Framework**: [vbPixelGameEngine](https://github.com/DualBrain/VbPixelGameEngine)
- **Graphics**: Pixel-based rendering
- **Window**: Full-screen mode (400x300 resolution)
- **Animation**: Smooth rotation animations with interpolation

### Python Version
- **Framework**: Pygame
- **Graphics**: Vector-based rendering
- **Window**: Windowed mode (800x600 resolution)
- **Animation**: Frame-based rotation animations

### Shared Features
- Identical game mechanics and scoring
- Chain reaction logic
- 10-move limit
- Visual feedback with highlighted animations
- Score and moves counter

## How to Play

1. **Start**: The game begins with 10 moves and a random arrangement of disk pointers
2. **Click**: Select any disk to start a chain reaction
3. **Observe**: Watch as the chain reaction propagates through the grid
4. **Strategize**: Plan your next move to maximize the chain length
5. **Score**: Each rotation in the chain adds points to your score
6. **Repeat**: Continue until all 10 moves are used
7. **Game Over**: Your final score is displayed
8. **Restart**: Press 'R' to play again

## How to Run

Clone the repository and navigate to the project directory first:
```bash
git clone https://github.com/Pac-Dessert1436/Ten-Steps-Ten-Thousand-Degrees.git
cd Ten-Steps-Ten-Thousand-Degrees
```

### VB.NET Version
1. **Requirements**: [.NET 9.0 Runtime](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)
2. **Dependencies**: vbPixelGameEngine.dll
3. **Execution**: (Build and run from source, no other dependencies required.)
   ```bash
   dotnet run
   ```

### Python Version
1. **Requirements**: Python 3.10+
2. **Dependencies**: Pygame library
3. **Installation**: 
   ```bash
   pip install pygame
   ```
4. **Execution**:
   ```bash
   python 10_steps_10000_deg.py
   ```

## Features

- **Dual Language Implementation**: Compare VB.NET and Python approaches to the same game
- **Smooth Animations**: Visual feedback during chain reactions
- **Strategic Gameplay**: Plan moves to maximize chain reactions
- **Score Tracking**: Real-time score and moves counter
- **Replayability**: Random initial disk arrangement each game

## License
This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.