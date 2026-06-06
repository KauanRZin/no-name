using Godot;

public partial class Book : Area2D
{
    // A cena de cutscene (GoToChurch.tscn)
    [Export] public PackedScene CutsceneScene { get; set; }
	public AnimatedSprite2D _sprite;
    [Export] public AudioStream InteractSound { get; set; }
    
    private bool _playerInside = false;

    public override void _Ready()
    {
		_sprite = GetNodeOrNull<AnimatedSprite2D>("AnimatedSprite2D");

        if (_sprite != null)
            _sprite.Play(); // toca a animação padrão (Autoplay)
        else
            GD.PrintErr("[Book] AnimatedSprite2D não encontrado!");
        BodyEntered += OnBodyEntered;
        BodyExited  += OnBodyExited;
    }

    public override void _Process(double delta)
    {
        if (_playerInside && Input.IsActionJustPressed("interact"))
            OpenBook();
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Player) _playerInside = true;
    }

    private void OnBodyExited(Node2D body)
    {
        if (body is Player) _playerInside = false;
    }

    private void OpenBook()
    {
        if (CutsceneScene == null)
        {
            GD.PrintErr("[Book] CutsceneScene não definida!");
            return;
        }
        // Toca o som antes de trocar de cena
        // Toca o som e só troca de cena quando terminar
    if (InteractSound != null)
    {
        var sfx = new AudioStreamPlayer();
        AddChild(sfx);
        sfx.Stream = InteractSound;
        sfx.Play();

        // Aguarda o som terminar para trocar de cena
        sfx.Finished += () => SceneManager.Instance.GoTo(CutsceneScene, "");
    }
    else
    {
        // Sem som, troca direto
        SceneManager.Instance.GoTo(CutsceneScene, "");
    }
    }
}