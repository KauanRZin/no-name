using Godot;
using System;

public partial class StateIdle : PlayerState
{
    public override void Enter()
	{
        GD.Print("Estou idle");
		//Animacao
	}

    public override string Process(double delta)
    {
        Player.Velocity = new Vector2(
			Mathf.MoveToward(Player.Velocity.X, 0 , Player.Speed),
			Player.Velocity.Y
		);

        if (Input.GetAxis("ui_left", "ui_right") != 0)
            return "StateMove";

        if (Input.IsActionJustPressed("jump") && Player.IsOnFloor())
            return "StateJump";

        return null;
    }
	public override void Exit() { }

}
