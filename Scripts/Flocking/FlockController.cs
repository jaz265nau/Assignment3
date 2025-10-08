using Godot;
using System.Collections.Generic;

public enum FlockMode { Ambient, Chase }

public partial class FlockController : Node2D
{
	[Export] public PackedScene AgentScene { get; set; }
	[Export] public int AgentCount { get; set; } = 30;
	[Export] public Rect2 SpawnArea { get; set; } = new Rect2(200,120,880,480);
	[Export] public FlockMode Mode { get; set; } = FlockMode.Ambient;
	[Export] public float ChaseSeconds { get; set; } = 12f;
	[Export] public float TargetWeightAmbient { get; set; } = 0.2f;
	[Export] public float TargetWeightChase { get; set; } = 1.2f;
	[Export] public Rect2 WorldBounds { get; set; } = new Rect2(0,0,1280,720);

	private readonly List<FlockAgent> _agents = new();
	private readonly List<FlockAgent> _tmpNeighbors = new();
	private float _chaseTimer;

	public override void _Ready()
	{
		if (AgentScene == null)
			AgentScene = GD.Load<PackedScene>("res://Entities/Flocking/boid_agent.tscn");

		var rng = new RandomNumberGenerator(); rng.Randomize();
		for (int i=0;i<AgentCount;i++)
		{
			var a = AgentScene.Instantiate<FlockAgent>();
			a.Position = new Vector2(
				rng.RandfRange(SpawnArea.Position.X, SpawnArea.End.X),
				rng.RandfRange(SpawnArea.Position.Y, SpawnArea.End.Y));
			a.WorldBounds = WorldBounds;
			_agents.Add(a);
			AddChild(a);
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		// optional countdown for chase
		if (Mode == FlockMode.Chase)
		{
			_chaseTimer -= (float)delta;
			if (_chaseTimer <= 0f) Mode = FlockMode.Ambient;
		}

		// get live player *this frame only*
		Node2D player = null;
		Vector2 playerPos = default;
		bool haveTarget = false;

		if (Mode == FlockMode.Chase)
		{
			player = GetTree().GetFirstNodeInGroup("player") as Node2D;
			if (player != null && GodotObject.IsInstanceValid(player) && player.IsInsideTree())
			{
				try { playerPos = player.GlobalPosition; haveTarget = true; }
				catch { haveTarget = false; Mode = FlockMode.Ambient; _chaseTimer = 0f; }
			}
			else
			{
				Mode = FlockMode.Ambient;
				_chaseTimer = 0f;
			}
		}

		float targetWeight = Mode == FlockMode.Chase ? TargetWeightChase : TargetWeightAmbient;
		Vector2? target = haveTarget ? playerPos : null;

		// update all agents
		for (int i=0;i<_agents.Count;i++)
		{
			var a = _agents[i];
			_tmpNeighbors.Clear();
			for (int j=0;j<_agents.Count;j++)
			{
				if (i==j) continue;
				var b = _agents[j];
				if (a.Position.DistanceTo(b.Position) <= a.PerceptionRadius)
					_tmpNeighbors.Add(b);
			}

			float original = a.TargetWeight;
			a.TargetWeight = targetWeight;
			a.WorldBounds = WorldBounds;
			a.Behave(_tmpNeighbors, target, (float)delta);
			a.TargetWeight = original;
		}
	}

	public void TriggerChase(float seconds)
	{
		Mode = FlockMode.Chase;
		_chaseTimer = seconds > 0 ? seconds : ChaseSeconds;
	}
}
