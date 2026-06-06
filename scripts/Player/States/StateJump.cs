using Godot;
using System;

public partial class StateJump : PlayerState
{
	[Export] public AudioStream JumpSound { get; set; }

	public override void Enter()
	{
		Player.Velocity = new Vector2(Player.Velocity.X , Player.JumpVelocity);
		var sfx = Player.GetNodeOrNull<AudioStreamPlayer>("SFX");
        if (sfx != null && JumpSound != null)
        {
            sfx.Stream = JumpSound;
            sfx.Play();
        }
	}
	
    public override string Process(double delta)
	{
		float direction = Input.GetAxis("ui_left", "ui_right");
        Player.Velocity = new Vector2(direction * Player.Speed, Player.Velocity.Y);
		if (Player.Velocity.Y > 0)
            return "StateFall";

        return null;
	}

}
