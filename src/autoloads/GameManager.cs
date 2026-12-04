using Godot;

public partial class GameManager : Node
{
    private const int MaxRounds = 5;

    public int RoundsPlayed { get; set; } = 0;
    public int FirstPlayerScore { get; set; } = 0;
    public int SecondPlayerScore { get; set; } = 0;

    [Signal]
    public delegate void UiUpdateScoreEventHandler(string player);

    [Signal]
    public delegate void UiUpdatePlayerColorOnScoreEventHandler(string player);

    [Signal]
    public delegate void UiToggleScoreMessageEventHandler(string player);

    [Signal]
    public delegate void UiGameOverEventHandler(string player);

    public override void _Ready()
    {
    }
    
    public void OnBallGoal(string player)
    {
        switch (player)
        {
            case "Player1":
                FirstPlayerScore += 1;
                break;
            case "Player2":
                SecondPlayerScore += 1;
                break;
        }

        EmitSignal(SignalName.UiUpdateScore, player);
        EmitSignal(SignalName.UiUpdatePlayerColorOnScore, player);
        EmitSignal(SignalName.UiToggleScoreMessage, player);
        GD.Print(player + " got a point!");

        RoundsPlayed += 1;

        if (RoundsPlayed >= MaxRounds)
        {
            if (FirstPlayerScore > SecondPlayerScore)
            {
                EmitSignal(SignalName.UiGameOver, "Player1");
            }
            else
            {
                EmitSignal(SignalName.UiGameOver, "Player2");
            }
        }
        else
        {
            RestartAfterDelay();
        }
    }

    private async void RestartAfterDelay()
    {
        await ToSignal(GetTree().CreateTimer(3.0, false), SceneTreeTimer.SignalName.Timeout);
        RestartScene();
    }

    public void RestartScene()
    {
        GetTree().ReloadCurrentScene();
    }

    public void RestartGame()
    {
        GetTree().ReloadCurrentScene();
        RoundsPlayed = 0;
        FirstPlayerScore = 0;
        SecondPlayerScore = 0;
        GetTree().Paused = !GetTree().Paused;
    }
}