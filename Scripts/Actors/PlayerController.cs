using Godot;

namespace StateMachineLab;

// Игрок может управляться и наносить урон врагу
public partial class PlayerController : CharacterBody3D
{
    [Export] public float MoveSpeed { get; set; } = 6.0f;
    [Export] public float MaxHealth { get; set; } = 100.0f;
    [Export] public float AttackDamage { get; set; } = 30.0f;
    [Export] public float AttackRange { get; set; } = 2.2f;

    public float Health { get; private set; }

    //При появлении узла регистрирует игрока в группе и задаёт начальное здоровье.
    public override void _Ready()
    {
        AddToGroup("player");
        Health = MaxHealth;
    }

    //Управление
    public override void _PhysicsProcess(double delta)
    {
        Vector2 input = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
        Vector3 direction = new(input.X, 0, input.Y);

        Velocity = new Vector3(direction.X * MoveSpeed, Velocity.Y, direction.Z * MoveSpeed);
        if (!IsOnFloor())
            Velocity += Vector3.Down * 20.0f * (float)delta;
        else if (Velocity.Y < 0)
            Velocity = new Vector3(Velocity.X, 0, Velocity.Z);

        MoveAndSlide();

        if (Input.IsActionJustPressed("attack"))
            TryAttack();
    }

    //Находит противника и наносит ему урон, только если он находится в радиусе удара.
    private void TryAttack()
    {
        var enemy = GetTree().GetFirstNodeInGroup("enemy") as Enemy;
        if (enemy == null || GlobalPosition.DistanceTo(enemy.GlobalPosition) > AttackRange)
            return;

        enemy.ApplyDamage(AttackDamage);
    }

    //Уменьшает здоровье игрока, не позволяя значению стать отрицательным.
    public void ApplyDamage(float amount)
    {
        Health = Mathf.Max(0, Health - amount);
    }
}
