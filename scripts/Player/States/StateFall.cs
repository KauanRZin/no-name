using Godot;
using System;

public partial class StateFall : PlayerState
{
	// Called when the node enters the scene tree for the first time.
	public override void Enter()
	{
		GD.Print("Caindo");
		//Player.GetNode<AnimationPlayer>("AnimationPlayer").Play("fall");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override string Process(double delta)
	{
		float direction = Input.GetAxis("ui_left", "ui_right");
        Player.Velocity = new Vector2(direction * Player.Speed, Player.Velocity.Y);

        // Pousou no chão
        if (Player.IsOnFloor())
        {
            if (direction != 0)
                return "StateMove";
            return "StateIdle";
        }

        return null;
	}
}
