# Assignment 3 – Flocking Behavior (Godot 4 C#)

**Author:** John Zeledon  
**Course:** IMG 420 – Game Programming  



---

## 🎮 Project Overview
This project demonstrates a **complete implementation of flocking behavior** using **Craig Reynolds’ Boids algorithm**, integrated into a 2D top-down shooter built in **Godot 4 (C#)**.  

The game includes:
- A **player** controlled with keyboard movement and mouse aim.  
- **Enemies** that safely chase the player using physics and path alignment.  
- A **flock** of autonomous agents (“Boids”) that exhibit emergent movement patterns such as cohesion, alignment, and separation.  
- A **trigger area** that causes the flock to chase the player temporarily before returning to ambient motion.

---

## 🧠 Flocking Algorithm
The flocking system is based on **three core Boids rules**:

1. **Cohesion** – Boids steer toward the average position of nearby flockmates.  
2. **Separation** – Boids avoid crowding neighbors.  
3. **Alignment** – Boids match the average heading of their neighbors.  

These rules are combined into a smooth steering vector every frame.  
The flock uses a **weighted combination** of these rules plus an optional **target-seeking vector** when the player triggers chase mode.

### Implementation Files
| File | Description |
|------|--------------|
| `Scripts/Flocking/FlockAgent.cs` | Handles per-agent steering logic, velocity, and rendering. |
| `Scripts/Flocking/FlockController.cs` | Manages the entire flock, neighbors, chase logic, and safety checks. |
| `Scripts/Flocking/DoorTrigger.cs` | Starts a timed flock chase when the player enters the trigger area. |
| `Scripts/Enemy.cs` | Safely tracks and moves toward the player with full null/disposed checks. |
| `Scripts/player.cs` | Handles player control, aiming, and group registration. |

---

## 🧩 Integration into Gameplay
The flock system enhances both **gameplay depth** and **visual feel**:

- During ambient mode, the flock drifts smoothly through the background, adding **dynamic motion** to the world.  
- When the player enters a special area (DoorTrigger), the flock **switches to chase mode**, briefly swarming toward the player.  
- After a set duration, the flock returns to ambient behavior, reinforcing a **living ecosystem effect** rather than static enemies.

This mechanic turns a simple shooter into a **living environment** with reactive motion, giving the player a sense of pressure and immersion without requiring complex AI pathfinding.

---

## 🧱 Technical Details
- **Engine:** Godot 4.4.1 Mono (.NET 8)  
- **Language:** C# (.NET 8 SDK)  
- **Project Structure:**  
  - `Scenes/` → Contains player, enemies, and flock scenes.  
  - `Scripts/` → All C# source files.  
  - `Entities/Flocking/` → Flock agent scene + resources.  
- **Build Tool:** `dotnet CLI` (set under `Editor → Editor Settings → Mono → Builds → dotnet CLI`)  

---

## 🧹 Safety & Stability
All scripts are written with **object lifetime safety** in mind:
- No references persist after a node is freed.  
- Every `GlobalPosition` access is guarded with validity checks and try/catch protection.  
- The flock controller auto-reacquires the player on respawn using Godot’s `"player"` group.  

These fixes ensure **zero ObjectDisposedException** errors even during player death or scene reloads.

---

## 🕹 How to Run
1. Install **Godot 4.4.1 Mono** from [godotengine.org/download](https://godotengine.org/download).  
2. Install **.NET 8 SDK** from [dotnet.microsoft.com](https://dotnet.microsoft.com/en-us/download).  
3. Open the project folder:  
