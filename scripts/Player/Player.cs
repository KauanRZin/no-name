using Godot;
using System;

public partial class Player : CharacterBody2D
{
	[Export] public float Speed = 200f;
	[Export] public float JumpVelocity = -400f;

	public float Gravity { get; private set; }


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		//_gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").As<float>();
	}
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		/*
		if (!IsOnFloor())
            Velocity = new Vector2(Velocity.X, Velocity.Y + _gravity * (float)delta);
		*/
        MoveAndSlide();
	}
}
