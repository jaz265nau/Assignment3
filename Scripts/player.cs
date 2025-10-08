using Godot;
using System;

public partial class player : CharacterBody2D
{
	[Export] public float Speed = 300f;

	public override void _Ready()
	{
		// Makes sure the player can always be found by other scripts.
		AddToGroup("player");
	}

	public override void _PhysicsProcess(double delta)
	{
		// Basic 2D top-down movement logic.
		Vector2 inputDir = Input.GetVector("left", "right", "up", "down");
		Velocity = inputDir * Speed;
		MoveAndSlide();

		// Player faces mouse cursor for shooting/aiming.
		LookAt(GetGlobalMousePosition());
	}

	// Optional helper method for death or cleanup.
	public void Die()
	{
		// Disable processing to avoid race conditions when freed.
		SetProcess(false);
		SetPhysicsProcess(false);
		QueueFree();
	}
}
