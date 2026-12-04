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
        if (@event.IsActionPressed("MENU") && HasValidMenu())
        {
            TogglePause();
            GetViewport().SetInputAsHandled();
        }
    }

    private bool HasValidMenu()
    {
        if (UiMenu == null)
        {
            return false;
        }

        if (GodotObject.IsInstanceValid(UiMenu))
        {
            return true;
        }

        UiMenu = null;
        return false;
    }

    private void TogglePause()
    {
        SetPaused(!GetTree().Paused);
    }

    private void SetPaused(bool value)
    {
        GetTree().Paused = value;
        if (HasValidMenu())
        {
            UiMenu.Visible = value;
        }
    }
}
