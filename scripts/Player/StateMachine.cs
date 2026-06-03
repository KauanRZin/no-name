using Godot;
using System;

public partial class StateMachine : Node
{
	[Export] public PlayerState _initialState;
	[Export] public Label StateLabel;
	public PlayerState _currentState;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		// Mostra todos os filhos encontrados
        GD.Print("=== StateMachine filhos ===");
        foreach (Node child in GetChildren())
        {
            GD.Print($"  filho: '{child.Name}' | tipo: {child.GetType().Name}");
        }
        PlayerState startState = _initialState ?? GetChild<PlayerState>(0);

        if (startState == null)
        {
            GD.PrintErr("ERRO: Nenhum estado inicial encontrado!");
            return;
        }

        GD.Print($"Estado inicial: {startState.Name}");

        _currentState = startState;
        _currentState.Enter();
        UpdateLabel();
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
        if (!HasNode(stateName))
        {
            GD.PrintErr($"ERRO: Nó '{stateName}' não encontrado em StateMachine!");
            GD.Print("Nós disponíveis:");
            foreach (Node child in GetChildren())
                GD.Print($"  → '{child.Name}'");
            return;
        }
		_currentState.Exit();
		_currentState = GetNode<PlayerState>(stateName);
		_currentState.Enter();
		UpdateLabel();
	}

	 private void UpdateLabel()
    {
        if (StateLabel != null)
            StateLabel.Text = _currentState.Name;
    }
}
