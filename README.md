# Assignment 3 – Flocking Behavior (Godot 4 C#)

**Student:** John Zeledon  
**Course:** IMG 420 – Game Programming  
**Engine:** Godot 4.4.1 (Mono / .NET 8)  
**Language:** C#  

---

## 🎮 Project Overview

For this assignment, I implemented a **flocking behavior system** using *Craig Reynolds’ Boids algorithm* inside a 2D top-down shooter game made with **Godot 4 (C#)**.

The goal of this project was to show how individual agents (called “boids”) can move together in a natural, group-like way. The flock can switch between calm ambient movement and a chase mode that targets the player. This not only demonstrates the algorithm but also adds new gameplay depth to my project.

---

## 🧠 Flocking Algorithm Summary

The system is based on three simple but powerful rules from the original Boids model:

1. **Cohesion** – Move toward the average position of nearby agents.  
2. **Separation** – Avoid getting too close to other agents.  
3. **Alignment** – Match the direction and speed of neighbors.  

By combining these, each boid behaves individually, but the overall group looks organized and lifelike. The math behind it produces emergent motion that feels natural without any hardcoded paths.

---

## 🕹️ How It Works in My Game

- When the game starts, the flock moves around freely in **ambient mode**.  
  The agents wander the screen and react to each other using the three flocking rules.  
- When the player enters a special **trigger area**, the flock switches into **chase mode** for a short time.  
  The whole group turns toward the player and swarms in their direction.  
- After a few seconds, the timer runs out and the flock returns to calm ambient movement.  

This back-and-forth behavior creates dynamic tension and variety during gameplay.

---

## 🧩 Scripts Overview

| File | Description |
|------|--------------|
| `Scripts/Flocking/FlockAgent.cs` | Handles boid movement, steering, and drawing. |
| `Scripts/Flocking/FlockController.cs` | Manages all agents, controls chase timer, and safely finds the player. |
| `Scripts/Flocking/DoorTrigger.cs` | Detects when the player enters the trigger zone and activates chase mode. |
| `Scripts/Enemy.cs` | Enemy AI that follows the player safely without causing runtime errors. |
| `Scripts/player.cs` | Controls player movement, aiming, and registration into the `"player"` group. |

---

## 🕊️ Use of Flocking and Its Impact on Game Design, Feel, and Experience

The **flocking behavior** in this project is based on *Craig Reynolds’ Boids algorithm*, which simulates the natural movement of groups such as birds, fish, or insects.  
This system was implemented through a combination of **cohesion, alignment, and separation rules**, allowing agents (“boids”) to move as a collective while maintaining organic individual motion.

### 🎯 Purpose and Integration
In this top-down shooter, flocking is used both as a **game mechanic** and as an **aesthetic enhancement**:

- **Ambient Behavior:**  
  When idle, the flock drifts smoothly around the environment, creating motion and atmosphere.  
  This subtle background animation gives the level a *living, breathing world* quality rather than a static scene.

- **Triggered Chase Behavior:**  
  When the player enters a **DoorTrigger** zone, the flock switches to **Chase Mode** for a limited time.  
  The boids coordinate and surge toward the player’s position, creating a moment of intensity and tension.  
  After the timer expires, they return to their calm, ambient state.

### 🎮 Improvement to Design, Feel, and Experience
- **Dynamic Gameplay:** The player experiences alternating calm and chaos moments instead of constant repetition.  
- **Natural Group Motion:** The boids move like a real swarm instead of random objects.  
- **Atmosphere:** Even when not chasing, the flock gives the world life and depth through background motion.  
- **Immersion:** Watching a coordinated group move unpredictably feels more realistic than simple scripted enemies.

### 💬 In My Words
Adding flocking to my game completely changed how it feels.  
Before, enemies just moved alone, but now the world feels more connected.  
The flock makes the level seem “alive,” and the chase sequences make gameplay more intense.  
It’s one of those mechanics that’s simple to describe but really adds personality and emotion once you see it in motion.

---

## 🧱 Technical Details

- **Language:** C#  
- **Build Tool:** `dotnet CLI`  
- **Project Structure:**  

