using Godot;

public partial class GlobalAudioManager : Node
{
    private AudioStreamPlayer _sfxWallBouncePlayer;
    private AudioStreamPlayer _sfxRachetHitPlayer;
    private AudioStreamPlayer _sfxPointScoredPlayer;

    [Signal]
    public delegate void SfxWallBounceEventHandler();

    [Signal]
    public delegate void SfxRachetHitEventHandler();

    [Signal]
    public delegate void SfxPointScoredEventHandler();

    public override void _Ready()
    {
        _sfxWallBouncePlayer = new AudioStreamPlayer();
        _sfxRachetHitPlayer = new AudioStreamPlayer();
        _sfxPointScoredPlayer = new AudioStreamPlayer();

        AddChild(_sfxWallBouncePlayer);
        AddChild(_sfxRachetHitPlayer);
        AddChild(_sfxPointScoredPlayer);

        _sfxWallBouncePlayer.Stream = GD.Load<AudioStream>("res://assets/sounds/wall_bounce.wav");
        _sfxRachetHitPlayer.Stream = GD.Load<AudioStream>("res://assets/sounds/racket_hit.wav");
        _sfxPointScoredPlayer.Stream = GD.Load<AudioStream>("res://assets/sounds/point_scored.wav");

        SfxWallBounce += PlaySfxWallBounce;
        SfxRachetHit += PlaySfxRachetHit;
        SfxPointScored += PlaySfxPointScored;
    }

    public void PlaySfxWallBounce()
    {
        _sfxWallBouncePlayer.Play();
    }

    public void PlaySfxRachetHit()
    {
        _sfxRachetHitPlayer.Play();
    }

    public void PlaySfxPointScored()
    {
        _sfxPointScoredPlayer.Play();
    }
}
