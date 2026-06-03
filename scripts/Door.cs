using Godot;
using System;

public partial class Door : Area2D
{
	[Export] public PackedScene TargetScene;
	[Export] public string TargetSpawnPoint;
	[Export] public bool RequireInteract = true;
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
        if (_playerInside && RequireInteract)
        {
            if (Input.IsActionJustPressed("interact"))
                EnterDoor();
        }
    }

	private void OnBodyEntered(Node2D body)
    {
        if (body is Player)
        {
            _playerInside = true;
            GD.Print("[Door] Player entrou na área.");
            // Se não precisar de interação, entra direto
            if (!RequireInteract)
                EnterDoor();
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
            GD.PrintErr("[Door] TargetScene não definida no inspetor!");
            return;
        }
        SceneManager.Instance.GoTo(TargetScene, TargetSpawnPoint);
    }
}

