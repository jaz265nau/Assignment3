using Godot;

public partial class Enemy : CharacterBody2D
{
	[Export] private float speed = 250f;

	public override void _PhysicsProcess(double delta)
	{
		// Always fetch the current player instance from the group
		var player = GetTree().GetFirstNodeInGroup("player") as Node2D;

		// If there's no live player, do nothing this frame
		if (player == null || !GodotObject.IsInstanceValid(player) || !player.IsInsideTree())
		{
			Velocity = Vector2.Zero;
			return;
		}

		// SAFEST: try to read GlobalPosition; bail out if the node was freed mid-frame
		Vector2 playerPos;
		try
		{
			playerPos = player.GlobalPosition;   // <-- was line 34 in your stack trace
		}
		catch
		{
			Velocity = Vector2.Zero;
			return;
		}

		var dir = playerPos - GlobalPosition;
		if (dir.Length() > 0.001f) dir = dir.Normalized();

		Velocity = dir * speed;
		MoveAndSlide();
	}
}
