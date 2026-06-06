using Godot;

public partial class AudioManager : Node
{
    public static AudioManager Instance { get; private set; }

    // Dois players separados — um pra música, um pra SFX
    private AudioStreamPlayer _musicPlayer;
    private AudioStreamPlayer _sfxPlayer;

    public override void _Ready()
    {
        Instance = this;

        // Cria os players em código — sem precisar de nós na cena
        _musicPlayer = new AudioStreamPlayer();
        _sfxPlayer   = new AudioStreamPlayer();

        AddChild(_musicPlayer);
        AddChild(_sfxPlayer);

        // Barramentos de áudio separados (opcional mas profissional)
        _musicPlayer.Bus = "Music";
        _sfxPlayer.Bus   = "SFX";

        GD.Print("[AudioManager] Iniciado.");
    }

    /// <summary>
    /// Toca uma música em loop. Se já estiver tocando a mesma, ignora.
    /// </summary>
    public void PlayMusic(AudioStream music, float volume = 0f)
    {
        if (music == null) return;

        // Evita reiniciar a mesma música
        if (_musicPlayer.Stream == music && _musicPlayer.Playing) return;

        _musicPlayer.Stream          = music;
        _musicPlayer.VolumeDb        = volume;
        _musicPlayer.Autoplay        = true;
        _musicPlayer.Play();

        GD.Print($"[AudioManager] Música: {music.ResourcePath}");
    }

    /// <summary>
    /// Para a música com fade opcional
    /// </summary>
    public void StopMusic()
    {
        _musicPlayer.Stop();
    }

    /// <summary>
    /// Toca um efeito sonoro único
    /// </summary>
    public void PlaySFX(AudioStream sfx, float volume = 0f)
    {
        if (sfx == null) return;

        _sfxPlayer.Stream   = sfx;
        _sfxPlayer.VolumeDb = volume;
        _sfxPlayer.Play();
    }
}