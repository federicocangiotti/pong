using Godot;

[GlobalClass]
public partial class Player : CharacterBody2D
{
    [Export]
    public int PlayerId { get; set; }

    [Export]
    public string PlayerName { get; set; }

    [Export]
    public int Speed { get; set; } = 500;

    private Vector2 _screenSize;

    public override void _Ready()
    {
        // Assign node name based on PlayerId
        Name = "Player" + PlayerId;

        _screenSize = GetViewport().GetVisibleRect().Size;
    }

    public override void _PhysicsProcess(double delta)
    {
        // PLAYER1_MOVE_UP, PLAYER2_MOVE_UP...ecc.
        float inputDir = Input.GetAxis("PLAYER" + PlayerId + "_MOVE_UP", "PLAYER" + PlayerId + "_MOVE_DOWN");

        if (inputDir != 0)
        {
            Vector2 position = Position;
            position.Y += inputDir * Speed * (float)delta;
            position.Y = Mathf.Clamp(position.Y, 0, _screenSize.Y);
            Position = position;
        }
    }
}
