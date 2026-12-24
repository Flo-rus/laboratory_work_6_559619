using Godot;
namespace StateMachineLab;

public partial class DemoHUD : CanvasLayer // Показывает подсказки управления, здоровье и текущее состояние ИИ.
{
    private Label _info = null!;
   
    public override void _Ready()
    {
        _info = GetNode<Label>("Info");
    }

    public override void _Process(double delta)
    {
        var player = GetTree().GetFirstNodeInGroup("player") as PlayerController;
        var enemy = GetTree().GetFirstNodeInGroup("enemy") as Enemy;
        if (player == null || enemy == null)
            return;

        var currentState = enemy.Machine.CurrentState;
        if (currentState == null)
            return;

        string stateName = currentState.GetType().Name.Replace("State", "");
        _info.Text =
            "WASD — движение   SPACE — удар по противнику\n" +
            $"Игрок: {player.Health:0} HP     Противник: {enemy.Health:0}/{enemy.MaxHealth:0} HP\n" +
            $"Текущее состояние ИИ: {stateName}";
    }
}
