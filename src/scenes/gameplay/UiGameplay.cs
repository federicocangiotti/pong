using Godot;

public partial class UiGameplay : Node
{
    [Export]
    public Player Player1Data { get; set; }

    [Export]
    public Player Player2Data { get; set; }

    [Export]
    public RichTextLabel ScoreMessagePlayer1 { get; set; }

    [Export]
    public RichTextLabel ScoreMessagePlayer2 { get; set; }

    [Export]
    public Label ScorePanelPlayer1 { get; set; }

    [Export]
    public Label ScorePanelPlayer2 { get; set; }

    [Export]
    public CanvasLayer GameOverUi { get; set; }

    private RichTextLabel _gameOverMessage;
    private GameManager _gameManager;

    public override void _Ready()
    {
        _gameOverMessage = GameOverUi.GetNode<RichTextLabel>("CenterContainer/Panel/CenterContainer/GameOverText");

        _gameManager = GetNode<GameManager>("/root/GameManager");
        _gameManager.UiUpdateScore += OnUpdateScore;
        _gameManager.UiUpdatePlayerColorOnScore += OnUpdatePlayerColor;
        _gameManager.UiToggleScoreMessage += OnToggleScoreMessage;
        _gameManager.UiGameOver += OnGameOver;

        OnUpdateScore("Player1");
        OnUpdateScore("Player2");
    }

    public override void _ExitTree()
    {
        if (_gameManager != null && GodotObject.IsInstanceValid(_gameManager))
        {
            _gameManager.UiUpdateScore -= OnUpdateScore;
            _gameManager.UiUpdatePlayerColorOnScore -= OnUpdatePlayerColor;
            _gameManager.UiToggleScoreMessage -= OnToggleScoreMessage;
            _gameManager.UiGameOver -= OnGameOver;
        }
    }

    private void OnUpdateScore(string player)
    {
        switch (player)
        {
            case "Player1":
                ScorePanelPlayer1.Text = _gameManager.FirstPlayerScore.ToString();
                break;
            case "Player2":
                ScorePanelPlayer2.Text = _gameManager.SecondPlayerScore.ToString();
                break;
        }
    }

    private void OnUpdatePlayerColor(string player)
    {
        ColorRect winner = null;
        switch (player)
        {
            case "Player1":
                winner = Player1Data.GetNode<ColorRect>("ColorRect");
                break;
            case "Player2":
                winner = Player2Data.GetNode<ColorRect>("ColorRect");
                break;
        }

        if (winner != null)
        {
            winner.Color = Colors.Green;
        }
    }

    private void OnToggleScoreMessage(string player)
    {
        switch (player)
        {
            case "Player1":
                ScoreMessagePlayer1.Text = "[blink freq=2][color=#00FF00][b]" + Player1Data.PlayerName + " got a point[/b][/color][/blink]";
                break;
            case "Player2":
                ScoreMessagePlayer2.Text = "[blink freq=2][color=#00FF00][b]" + Player2Data.PlayerName + " got a point[/b][/color][/blink]";
                break;
        }
    }

    private void OnGameOver(string player)
    {
        switch (player)
        {
            case "Player1":
                _gameOverMessage.Text = "[color=#FFFFFF][b][center]Game Over[/center]\n\nWinner: " + Player1Data.PlayerName + "[/b][/color]";
                break;
            case "Player2":
                _gameOverMessage.Text = "[color=#FFFFFF][b][center]Game Over[/center]\n\nWinner: " + Player2Data.PlayerName + "[/b][/color]";
                break;
        }

        GameOverUi.Visible = true;
        Player1Data.SetPhysicsProcess(false);
        Player2Data.SetPhysicsProcess(false);
    }
}
