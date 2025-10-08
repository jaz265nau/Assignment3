using Godot;

public partial class DoorTrigger : Area2D
{
	[Export] public NodePath FlockControllerPath { get; set; }
	[Export] public float ChaseSeconds { get; set; } = 12f;
	[Export] public bool OneShot { get; set; } = true;

	private bool _fired;
	private FlockController _flock;

	public override void _Ready()
	{
		_flock = GetNodeOrNull<FlockController>(FlockControllerPath);
		BodyEntered += OnBodyEntered;
	}

	private void OnBodyEntered(Node2D body)
	{
		if (_fired && OneShot) return;
		if (body != null && body.IsInGroup("player"))
		{
			_flock?.TriggerChase(ChaseSeconds);
			_fired = true;
		}
	}
}
