# Unity Tech Demo — Box Collector

A Unity 2022.3 LTS technical demonstration showcasing professional C# architecture patterns.

## 🎮 Gameplay
- Move a player (WASD) around a platform.
- Collect 5 animated boxes, each releases a physics-driven ball.
- Player grows taller with each collected box.
- Win/Lose conditions with restart functionality.

## 🏗️ Architecture Highlights

### Design Patterns
- **Singleton Pattern** — `GameManager` for global game state
- **Observer Pattern** — C# `Action<T>` events for decoupled UI updates
- **Interface Segregation** — `IInteractable` for extensible interaction system

### Code Standards
- Organized **namespaces**: `Game.Player`, `Game.Gameplay`, `Game.Core.Interfaces`, `Game.UI`
- **XML documentation** comments on all public APIs
- **SerializeField + [Header]** attributes for designer-friendly Inspector
- **Proper event cleanup** in `OnDestroy()` to prevent memory leaks
- **Coroutines** for sequenced animation logic
- **RequireComponent** attributes for safe dependency declaration

### Project Structure
Assets/
Scripts/
GameManager.cs # Singleton, event-driven state manager
PlayerController.cs # Rigidbody movement + growth + fall detection
CollectibleBox.cs # Coroutine-animated collectible with ball spawn
Coin.cs # Simple IInteractable example
UIManager.cs # Score + Win/Lose UI manager
IInteractable.cs # Interaction contract interface

## 🛠️ Tech Stack
- Unity 2022.3 LTS
- C# (.NET Standard 2.1)
- TextMesh Pro for UI
- Built-in Render Pipeline

## ▶️ How to Run
1. Open the project in Unity 2022.3 LTS or higher.
2. Open `Assets/Scenes/SampleScene.unity`.
3. Press Play.

## 👤 Author
Built as a technical demonstration of Unity C# architecture for game development projects.
