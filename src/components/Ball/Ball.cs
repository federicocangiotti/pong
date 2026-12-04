using Godot;

public partial class Ball : CharacterBody2D
{
    private const int SpeedIncrement = 50;
    private const int MaxSpeed = 1500;

    private int _speed = 500;
    private Vector2 _direction = Vector2.Zero;
    private KinematicCollision2D _collision;
    private Node _collider;
    private Vector2 _normal = Vector2.Zero;

    private bool _hasNotBeenScored = true;

    private GlobalAudioManager _audioManager;

    [Signal]
    public delegate void GoalEventHandler(string player);

    public override void _Ready()
    {
        _audioManager = GetNode<GlobalAudioManager>("/root/GlobalAudioManager");

        Goal += GetNode<GameManager>("/root/GameManager").OnBallGoal;

        int xDirection = (int)(GD.Randi() & 2) - 1;
        int yDirection = (int)(GD.Randi() & 2) - 1;
        Velocity = new Vector2(xDirection * _speed, yDirection * _speed);
    }

    public override void _PhysicsProcess(double delta)
    {
        _collision = MoveAndCollide(Velocity * (float)delta);

        // stop if no collision is detected
        if (_collision == null)
        {
            return;
        }

        // get collider information
        _collider = _collision.GetCollider() as Node;

        // get normal vector of collision
        _normal = _collision.GetNormal();

        _direction = Velocity.Normalized();
        _direction = _direction.Bounce(_normal);

        switch (_collider?.Name.ToString())
        {
            case "Player1":
            case "Player2":
                _speed = Mathf.Min(_speed + SpeedIncrement, MaxSpeed);
                Velocity = _direction * _speed;

                _audioManager.EmitSignal(GlobalAudioManager.SignalName.SfxRacketHit);
                break;
            case "ScoreSpotLeft":
                if (_hasNotBeenScored)
                {
                    Velocity = Vector2.Zero;
                    EmitSignal(SignalName.Goal, "Player2");
                    _hasNotBeenScored = false;

                    _audioManager.EmitSignal(GlobalAudioManager.SignalName.SfxPointScored);
                }
                break;
            case "ScoreSpotRight":
                if (_hasNotBeenScored)
                {
                    Velocity = Vector2.Zero;
                    EmitSignal(SignalName.Goal, "Player1");
                    _hasNotBeenScored = false;

                    _audioManager.EmitSignal(GlobalAudioManager.SignalName.SfxPointScored);
                }
                break;
            default:
                Velocity = _direction * _speed;
                _audioManager.EmitSignal(GlobalAudioManager.SignalName.SfxWallBounce);
                break;
        }
    }
}
