using Godot;
using System;

public partial class Door : Area2D
{
	[Export] public PackedScene TargetScene {get;set;}
	[Export] public string TargetSpawnPoint{get;set;} = "default";
	private bool _playerInside = false;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
        BodyExited  += OnBodyExited;
	}

	public override void _Process(double delta)
    {
        // Se precisar de interação, espera o jogador apertar a tecla
        if (_playerInside && Input.IsActionJustPressed("interact"))
        {
            EnterDoor();
        }
    }

	private void OnBodyEntered(Node2D body)
    {
        if (body is Player)
        {
            _playerInside = true;
        }
    }
	private void OnBodyExited(Node2D body)
    {
        if (body is Player)
            _playerInside = false;
    }

	private void EnterDoor()
    {
         if (TargetScene == null)
        {
            GD.PrintErr($"[Door : {Name}] TargetScene não definida no inspetor!");
            return;
        }
        SceneManager.Instance.GoTo(TargetScene, TargetSpawnPoint);
    }
}

