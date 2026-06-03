using Godot;
using System;

public partial class SceneManager : Node
{
	public static SceneManager Instance {get;private set;}
	public string SpawnPoint { get; private set; }

	public override void _Ready()
	{
		Instance = this;
		GD.Print("[SceneManager] Iniciado.");
	}

	public void GoTo(PackedScene scene, string spawnPoint)
    {
        if (scene == null)
        {
            GD.PrintErr("[SceneManager] GoTo chamado com scene null!");
            return;
        }
		SpawnPoint = spawnPoint;
        GD.Print($"[SceneManager] Indo para cena. SpawnPoint: '{spawnPoint}'");
        GetTree().ChangeSceneToPacked(scene);
    }
}
