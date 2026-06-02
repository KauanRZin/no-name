using Godot;
using System;

public partial class StateMachine : Node
{
	private PlayerState _currentState;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_currentState = GetChild<PlayerState>(0);
		_currentState.Enter();
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		string next = _currentState.Process(delta);
		if(next != null)
			ChangeState(next);
	}

	private void ChangeState(string stateName)
	{
		_currentState.Exit();
		_currentState = GetNode<PlayerState>(stateName);
		_currentState.Enter();
	}
}
