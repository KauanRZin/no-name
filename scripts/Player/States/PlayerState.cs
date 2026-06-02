using Godot;
using System;

public abstract partial class PlayerState : Node
{
	protected Player Player;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Player = GetParent().GetParent<Player>();
	}
	public virtual void Enter() { }
    public virtual void Exit()  { }
	public abstract string Process(double delta);
}
