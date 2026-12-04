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

    private float _paddleHalfHeight = 80.0f;

    public override void _Ready()
    {
        // Assign node name based on PlayerId
        Name = "Player" + PlayerId;

        if (GetNodeOrNull<CollisionShape2D>("CollisionShape2D")?.Shape is RectangleShape2D shape)
        {
            _paddleHalfHeight = shape.Size.Y / 2.0f;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        // PLAYER1_MOVE_UP, PLAYER2_MOVE_UP...ecc.
        float inputDir = Input.GetAxis("PLAYER" + PlayerId + "_MOVE_UP", "PLAYER" + PlayerId + "_MOVE_DOWN");

        if (inputDir != 0)
        {
            Vector2 position = Position;
            position.Y += inputDir * Speed * (float)delta;

            // Keep the whole paddle inside the viewport, even after a window resize.
            float screenHeight = GetViewportRect().Size.Y;
            position.Y = Mathf.Clamp(position.Y, _paddleHalfHeight, screenHeight - _paddleHalfHeight);

            Position = position;
        }
    }
}
