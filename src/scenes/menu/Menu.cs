using Godot;

public partial class Menu : CanvasLayer
{
    public override void _Ready()
    {
        GetNode<UIManager>("/root/UIManager").UiMenu = this;

        // Allign visibility to the tree's paused state
        Visible = GetTree().Paused;
    }

    public override void _ExitTree()
    {
        var uiManager = GetNodeOrNull<UIManager>("/root/UIManager");
        if (uiManager != null && uiManager.UiMenu == this)
        {
            uiManager.UiMenu = null;
        }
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
