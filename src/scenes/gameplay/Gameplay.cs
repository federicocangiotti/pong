using System.Threading.Tasks;
using Godot;

public partial class Gameplay : Node2D
{
    [Export]
    public float WallThickness { get; set; } = 32.0f;

    private Vector2 _viewportSize;

    [Export]
    public CharacterBody2D Ball { get; set; }

    [Export]
    public CharacterBody2D Player1 { get; set; }

    [Export]
    public CharacterBody2D Player2 { get; set; }

    // Static bodies for the walls and score spots
    [Export]
    public StaticBody2D TopWall { get; set; }

    [Export]
    public StaticBody2D BottomWall { get; set; }

    [Export]
    public StaticBody2D ScoreSpotLeft { get; set; }

    [Export]
    public StaticBody2D ScoreSpotRight { get; set; }

    // Shape2D children of the wall and score spot static bodies
    private CollisionShape2D _topWallShape;
    private CollisionShape2D _bottomWallShape;
    private CollisionShape2D _scoreSpotLeftShape;
    private CollisionShape2D _scoreSpotRightShape;

    [Export]
    public Line2D Net { get; set; }

    private Viewport _viewport;

    public override void _Ready()
    {
        _topWallShape = TopWall.GetChild<CollisionShape2D>(0);
        _bottomWallShape = BottomWall.GetChild<CollisionShape2D>(0);
        _scoreSpotLeftShape = ScoreSpotLeft.GetChild<CollisionShape2D>(0);
        _scoreSpotRightShape = ScoreSpotRight.GetChild<CollisionShape2D>(0);

        _viewport = GetViewport();
        _viewport.SizeChanged += PositionAndExtendWalls;
        _viewport.SizeChanged += PositionPlayers;
        _viewport.SizeChanged += PositionNet;
        _viewport.SizeChanged += PositionBall;

        _ = InitializePositionsAsync();
    }

    public override void _ExitTree()
    {
        if (_viewport != null && GodotObject.IsInstanceValid(_viewport))
        {
            _viewport.SizeChanged -= PositionAndExtendWalls;
            _viewport.SizeChanged -= PositionPlayers;
            _viewport.SizeChanged -= PositionNet;
            _viewport.SizeChanged -= PositionBall;
        }
    }

    private async Task InitializePositionsAsync()
    {
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

        if (!GodotObject.IsInstanceValid(this))
        {
            return;
        }

        PositionAndExtendWalls();
        PositionPlayers();
        PositionBall();
        PositionNet();
    }

    private void UpdateViewportSize()
    {
        _viewportSize = GetViewportRect().Size;
    }

    private void PositionAndExtendWalls()
    {
        UpdateViewportSize();

        TopWall.Position = new Vector2(_viewportSize.X / 2.0f, 0.0f);
        ((RectangleShape2D)_topWallShape.Shape).Size = new Vector2(_viewportSize.X, WallThickness);

        BottomWall.Position = new Vector2(_viewportSize.X / 2.0f, _viewportSize.Y);
        ((RectangleShape2D)_bottomWallShape.Shape).Size = new Vector2(_viewportSize.X, WallThickness);

        ScoreSpotLeft.Position = new Vector2(0.0f, _viewportSize.Y / 2.0f);
        ((RectangleShape2D)_scoreSpotLeftShape.Shape).Size = new Vector2(WallThickness, _viewportSize.Y);

        ScoreSpotRight.Position = new Vector2(_viewportSize.X, _viewportSize.Y / 2.0f);
        ((RectangleShape2D)_scoreSpotRightShape.Shape).Size = new Vector2(WallThickness, _viewportSize.Y);
    }

    private void PositionPlayers()
    {
        UpdateViewportSize();

        Player1.Position = new Vector2(WallThickness, _viewportSize.Y / 2.0f);
        Player2.Position = new Vector2(_viewportSize.X - WallThickness, _viewportSize.Y / 2.0f);
    }

    private void PositionBall()
    {
        UpdateViewportSize();
        Ball.Position = new Vector2(_viewportSize.X / 2.0f, _viewportSize.Y / 2.0f);
    }

    private void PositionNet()
    {
        UpdateViewportSize();
        Net.Points = new[]
        {
            new Vector2(_viewportSize.X / 2.0f, 0.0f),
            new Vector2(_viewportSize.X / 2.0f, _viewportSize.Y),
        };
    }
}
