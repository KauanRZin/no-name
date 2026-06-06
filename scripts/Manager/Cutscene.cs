using Godot;

public partial class Cutscene : Node
{
    // A cena pra onde vai depois da cutscene
    [Export] public PackedScene NextScene      { get; set; }
    [Export] public string      NextSpawnPoint { get; set; } = "end";

    // Quantos segundos fica na tela
    [Export] public float Duration { get; set; } = 3f;

    private float _timer = 0f;

    public override void _Process(double delta)
    {
        _timer += (float)delta;

        // Quando acabar o tempo, vai pra próxima cena
        if (_timer >= Duration)
            GoNext();
    }

    private void GoNext()
    {
        if (NextScene == null)
        {
            GD.PrintErr("[Cutscene] NextScene não definida!");
            return;
        }
        SceneManager.Instance.GoTo(NextScene, NextSpawnPoint);
    }
}