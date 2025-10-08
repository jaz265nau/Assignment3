
using Godot;
using System;
using System.Collections.Generic;

[GlobalClass]
public partial class FlockAgent : Node2D
{
    [Export] public float MaxSpeed { get; set; } = 140f;
    [Export] public float MaxForce { get; set; } = 220f;
    [Export] public float PerceptionRadius { get; set; } = 120f;
    [Export] public float SeparationRadius { get; set; } = 45f;

    [Export] public float AlignmentWeight { get; set; } = 1.0f;
    [Export] public float CohesionWeight { get; set; } = 0.9f;
    [Export] public float SeparationWeight { get; set; } = 1.5f;
    [Export] public float TargetWeight { get; set; } = 0.8f;

    [Export] public bool WrapBounds { get; set; } = true;

    public Vector2 Velocity = Vector2.Zero;
    public Vector2 Acceleration = Vector2.Zero;
    public Rect2 WorldBounds = new Rect2(0,0,1280,720);

    public override void _Ready()
    {
        var rng = new RandomNumberGenerator(); rng.Randomize();
        Velocity = Vector2.Right.Rotated(rng.RandfRange(-Mathf.Pi, Mathf.Pi)) * (MaxSpeed * 0.6f);
        SetPhysicsProcess(true);
    }

    public override void _PhysicsProcess(double delta)
    {
        Velocity += Acceleration * (float)delta;
        Velocity = Velocity.LimitLength(MaxSpeed);
        Position += Velocity * (float)delta;
        Rotation = Velocity.Angle();

        if (WrapBounds)
        {
            var pos = Position;
            if (pos.X < WorldBounds.Position.X) pos.X = WorldBounds.End.X;
            else if (pos.X > WorldBounds.End.X) pos.X = WorldBounds.Position.X;
            if (pos.Y < WorldBounds.Position.Y) pos.Y = WorldBounds.End.Y;
            else if (pos.Y > WorldBounds.End.Y) pos.Y = WorldBounds.Position.Y;
            Position = pos;
        }

        Acceleration = Vector2.Zero;
        QueueRedraw();
    }

    public void ApplyForce(Vector2 force)
    {
        if (force.Length() > MaxForce) force = force.Normalized() * MaxForce;
        Acceleration += force;
    }

    public void SteerTo(Vector2 desired, float weight = 1f)
    {
        var steer = desired - Velocity;
        ApplyForce(steer * weight);
    }

    public void Behave(List<FlockAgent> neighbors, Vector2? target, float dt)
    {
        var align = Vector2.Zero;
        var cohesion = Vector2.Zero;
        var separation = Vector2.Zero;
        int count = 0, sepCount = 0;

        foreach (var n in neighbors)
        {
            if (n == this) continue;
            var d = Position.DistanceTo(n.Position);
            if (d < PerceptionRadius)
            {
                align += n.Velocity;
                cohesion += n.Position;
                count++;
            }
            if (d < SeparationRadius && d > 0.001f)
            {
                separation += (Position - n.Position).Normalized() / Mathf.Max(d, 0.01f);
                sepCount++;
            }
        }

        if (count > 0)
        {
            align = (align / count).Normalized() * MaxSpeed;
            cohesion = ((cohesion / count) - Position).Normalized() * MaxSpeed;
        }
        else { align = Velocity; cohesion = Vector2.Zero; }

        if (sepCount > 0) separation = (separation / sepCount).Normalized() * MaxSpeed;

        SteerTo(align, AlignmentWeight);
        SteerTo(cohesion, CohesionWeight);
        SteerTo(separation, SeparationWeight);

        if (target.HasValue)
        {
            var desired = (target.Value - Position).Normalized() * MaxSpeed;
            SteerTo(desired, TargetWeight);
        }
    }

    public override void _Draw()
    {
        var p1 = new Vector2(10, 0);
        var p2 = new Vector2(-8, 6);
        var p3 = new Vector2(-8, -6);
        DrawPolygon(new Vector2[] { p1, p2, p3 }, new Color[] { new Color(1,1,1), new Color(1,1,1), new Color(1,1,1) });
    }
}
