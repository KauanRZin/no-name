using Godot;
using System;

public abstract partial class PlayerState : Node
{

	protected Player Player;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		var parent = GetParent();
        GD.Print($"[{Name}] pai direto: {parent?.Name} ({parent?.GetType().Name})");

        Player = GetParent().GetParent<Player>();

        if (Player == null)
            GD.PrintErr($"[{Name}] ERRO: Player não encontrado! Verifique a hierarquia.");
        else
            GD.Print($"[{Name}] Player encontrado: {Player.Name}");
	}
	public virtual void Enter() { }
    public virtual void Exit()  { }
	public abstract string Process(double delta);
}
