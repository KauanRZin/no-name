using Godot;
using System;

public partial class StateMove : PlayerState
{
	[Export] public AudioStream MoveSound { get; set; }

	// Called when the node enters the scene tree for the first time.
	public override void Enter()
	{
		GD.Print("Andando");
		var sfx = Player.GetNodeOrNull<AudioStreamPlayer>("SFX");

		if (sfx != null && MoveSound != null)
        {
            sfx.Stream = MoveSound;
            sfx.Play();
        }

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override string Process(double delta)
	{
		float direction = Input.GetAxis("ui_left", "ui_right");
		Player.Velocity = new Vector2(direction * Player.Speed, Player.Velocity.Y);

		var sprite = Player.GetNode<Sprite2D>("Sprite2D");
        if (direction != 0)
            sprite.FlipH = direction < 0;

		if (direction == 0)
            return "StateIdle";
		if (Input.IsActionJustPressed("jump") && Player.IsOnFloor())
            return "StateJump";

		if (!Player.IsOnFloor())
            return "StateFall";
			
		return null;

	}
}
