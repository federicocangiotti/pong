using Godot;

public partial class GameManager : Node
{
    private const int MaxRounds = 5;

    private int _restartGeneration;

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
        int generation = ++_restartGeneration;

        await ToSignal(GetTree().CreateTimer(3.0, false), SceneTreeTimer.SignalName.Timeout);

        // Ignore the timer if the scene was restarted manually in the meantime.
        if (generation != _restartGeneration)
        {
            return;
        }

        RestartScene();
    }

    public void RestartScene()
    {
        _restartGeneration++;
        GetTree().ReloadCurrentScene();
    }

    public void RestartGame()
    {
        _restartGeneration++;
        GetTree().Paused = false;

        RoundsPlayed = 0;
        FirstPlayerScore = 0;
        SecondPlayerScore = 0;

        GetTree().ReloadCurrentScene();
    }
}
