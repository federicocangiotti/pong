using Godot;

public partial class Menu : CanvasLayer
{
    public override void _Ready()
    {
        GetNode<UIManager>("/root/UIManager").UiMenu = this;

        // Allign visibility to the tree's paused state
        Visible = GetTree().Paused;
    }

    private void OnExitPressed()
    {
        GetTree().Quit();
    }

    private void OnRestartGamePressed()
    {
        GetNode<GameManager>("/root/GameManager").RestartGame();
    }
}
