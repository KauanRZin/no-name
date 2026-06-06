using Godot;
using System;

public partial class Player : CharacterBody2D
{
	[Export] public float Speed = 200f;
	[Export] public float JumpVelocity = -400f;

	public float Gravity { get; private set; }


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").As<float>();
		CallDeferred(MethodName.TrySpawn);
	}
	

	public override void _PhysicsProcess(double delta)
	{
		
		if (!IsOnFloor()){
            Velocity = new Vector2(Velocity.X, Velocity.Y + Gravity * (float)delta);
		}
		
        MoveAndSlide();
	}


	private void TrySpawn()
	{
		if(SceneManager.Instance == null)
		{
			GD.Print("[Player] Sem SceneManager, usando posição padrão.");
            return;
		}
		string spawnName = SceneManager.Instance.SpawnPoint;

		if (string.IsNullOrEmpty(spawnName))
        {
            GD.Print("[Player] SpawnPoint vazio, usando posição padrão.");
            return;
        }
		var spawnMarker = GetTree().CurrentScene.GetNodeOrNull<Marker2D>(spawnName);

        if (spawnMarker != null)
        {
            GlobalPosition = spawnMarker.GlobalPosition;
            GD.Print($"[Player] Spawnou em: {spawnName} → {GlobalPosition}");
        }
		else
        {
            GD.PrintErr($"[Player] Marker2D '{spawnName}' não encontrado na cena!");
        }

	}
}
