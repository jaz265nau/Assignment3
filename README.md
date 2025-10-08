# Assignment 3 – Flocking Behavior Integration (Godot 4 + C#)

**Student:** John Zeledon  
**Course:** IMG-420 / Game Programming  
**Assignment:** Implement and integrate flocking behavior using the Boids algorithm in a 2D game.

---

## 📘 Overview

For this assignment, I integrated **Craig Reynolds’ Boids algorithm** into my 2D top-down shooter made in **Godot 4 (.NET/C#)**.  
The flocking system simulates natural group movement through **alignment**, **cohesion**, and **separation** forces, creating realistic swarming behavior.  
It is demonstrated in two ways:  
1. As a **game mechanic**, where a flock of enemies dynamically chases the player.  
2. As an **ambient behavior**, where agents move naturally to enhance visual depth.

---

## 🧠 Implementation Details

- `Scripts/Flocking/FlockAgent.cs` – Individual agent motion using vector steering for alignment, cohesion, separation, and optional target seeking.  
- `Scripts/Flocking/FlockController.cs` – Manages a group of agents, calculates nearby neighbors, and switches between ambient and chase modes.  
- `Scripts/Flocking/DoorTrigger.cs` – Triggers the flock to switch into chase mode when the player enters a specific zone.  
- `Entities/Flocking/boid_agent.tscn` / `Scenes/flock_controller.tscn` – Prefab scenes to easily reuse the flocking system.  
- `Scenes/main_game_boids.tscn` – Demonstration scene integrating the flock into the original shooter.

The chase mechanic runs for a limited duration, after which the flock smoothly returns to ambient movement.

---

## 🎮 How Flocking Improves Design, Feel, and Experience

| Aspect | Improvement |
|:-------|:-------------|
| **Design** | Adds an AI system that behaves naturally in groups, providing reusable logic for enemies or background effects. |
| **Game Feel** | Creates smooth, organic motion that gives the game world life and energy. |
| **Experience** | The timed chase mode introduces tension and release, improving pacing and player engagement. |
| **Aesthetics** | The ambient flocking enhances atmosphere, making scenes feel more dynamic even without combat. |

Flocking transforms what were once simple enemy spawns into believable, coordinated behaviors — improving realism, excitement, and immersion.

---

## ⚙️ How to Run

1. Open the project in **Godot 4.1+ .NET (Mono)**.  
2. In the editor, go to **Editor → Editor Settings → Mono → Builds → Build Tool → dotnet CLI**.  
3. Open `Scenes/main_game_boids.tscn`.  
4. Press **Play**:  
   - Flock idles in **ambient** mode.  
   - When the player enters the trigger area, the flock switches to **chase** mode for ~12 seconds.  

---

## 🧾 Requirements Checklist

| Requirement | Status | Details |
|--------------|---------|---------|
| Implement Reynolds’ Boids algorithm | ✅ | Alignment, cohesion, separation, and steering logic implemented in `FlockAgent.cs`. |
| Demonstrate integration in a game | ✅ | Ambient and chase modes integrated into the shooter gameplay. |
| Describe how flocking improves design, feel, and experience | ✅ | Explained clearly above. |
| Submit GitHub branch or repo | ✅ | `assignment3-flocking` branch recommended. |

---

## 💾 Submission

Push this project to your GitHub repository:
```bash
git checkout -b assignment3-flocking
git add .
git commit -m "Assignment 3: Flocking Behavior Integration (Boids Algorithm)"
git push -u origin assignment3-flocking
```

Submit your **GitHub branch link** in Canvas.

---

**Result:**  
A fully functional 2D top-down shooter demonstrating flocking behavior that enhances gameplay pacing, world motion, and player immersion.
