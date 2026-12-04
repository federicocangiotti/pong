using Godot;

public partial class GlobalAudioManager : Node
{
    private AudioStreamPlayer _sfxWallBouncePlayer;
    private AudioStreamPlayer _sfxRacketHitPlayer;
    private AudioStreamPlayer _sfxPointScoredPlayer;

    [Signal]
    public delegate void SfxWallBounceEventHandler();

    [Signal]
    public delegate void SfxRacketHitEventHandler();

    [Signal]
    public delegate void SfxPointScoredEventHandler();

    public override void _Ready()
    {
        _sfxWallBouncePlayer = CreateSfxPlayer("res://assets/sounds/wall_bounce.wav");
        _sfxRacketHitPlayer = CreateSfxPlayer("res://assets/sounds/racket_hit.wav");
        _sfxPointScoredPlayer = CreateSfxPlayer("res://assets/sounds/point_scored.wav");

        SfxWallBounce += PlaySfxWallBounce;
        SfxRacketHit += PlaySfxRacketHit;
        SfxPointScored += PlaySfxPointScored;
    }

    private AudioStreamPlayer CreateSfxPlayer(string streamPath)
    {
        var player = new AudioStreamPlayer
        {
            Bus = "SFX",
            Stream = GD.Load<AudioStream>(streamPath),
        };

        AddChild(player);
        return player;
    }

    public void PlaySfxWallBounce()
    {
        _sfxWallBouncePlayer.Play();
    }

    public void PlaySfxRacketHit()
    {
        _sfxRacketHitPlayer.Play();
    }

    public void PlaySfxPointScored()
    {
        _sfxPointScoredPlayer.Play();
    }
}
