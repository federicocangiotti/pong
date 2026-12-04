using Godot;

public partial class UIManager : Node
{
    // Dependency injection
    public CanvasLayer UiMenu { get; set; } = null;

    public override void _Ready()
    {
        ProcessMode = ProcessModeEnum.Always;
    }

    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("MENU") && UiMenu != null)
        {
            TogglePause();
            GetViewport().SetInputAsHandled();
        }
    }

    private void TogglePause()
    {
        SetPaused(!GetTree().Paused);
    }

    private void SetPaused(bool value)
    {
        GetTree().Paused = value;
        if (UiMenu != null)
        {
            UiMenu.Visible = value;
        }
    }
}
